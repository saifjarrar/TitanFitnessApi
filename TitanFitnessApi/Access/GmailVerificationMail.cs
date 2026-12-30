using System.Buffers.Text;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TitanFitnessApi.Access;

public sealed class GmailVerificationMail(
    HttpClient client,
    IConfiguration configuration,
    ILogger<GmailVerificationMail> logger) : IVerificationMail
{
    private const string TokenEndpoint = "https://oauth2.googleapis.com/token";
    private const string SendEndpoint = "https://gmail.googleapis.com/gmail/v1/users/me/messages/send";

    public async Task SendAsync(string recipient, string code, bool activation, CancellationToken token)
    {
        var settings = configuration.GetSection("Gmail").Get<GmailSettings>();
        if (settings is null || !settings.IsValid())
        {
            logger.LogError("Check Gmail client credentials, refresh token and sender address");
            throw new MailUnavailableException();
        }

        if (!IsPlainAddress(recipient))
        {
            logger.LogWarning("Invalid verification recipient");
            throw new MailUnavailableException();
        }

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(TimeSpan.FromSeconds(10));
        try
        {
            var accessToken = await RefreshAccessTokenAsync(settings, deadline.Token);
            var raw = EncodeMessage(settings.SenderEmail, recipient, code, activation);
            await SendMessageAsync(accessToken, raw, deadline.Token);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("Gmail verification delivery timed out");
            throw new MailUnavailableException();
        }
        catch (Exception error) when (error is HttpRequestException or JsonException or IOException or FormatException)
        {
            logger.LogWarning("Gmail verification failed with {FailureType}", error.GetType().Name);
            throw new MailUnavailableException();
        }
    }

    private async Task<string> RefreshAccessTokenAsync(GmailSettings settings, CancellationToken token)
    {
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = settings.ClientId,
            ["client_secret"] = settings.ClientSecret,
            ["refresh_token"] = settings.RefreshToken,
            ["grant_type"] = "refresh_token"
        });
        using var response = await client.PostAsync(TokenEndpoint, form, token);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning("Google OAuth rejected token refresh with HTTP {Status}", (int)response.StatusCode);
            throw new MailUnavailableException();
        }

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>(token);
        if (string.IsNullOrWhiteSpace(result?.AccessToken))
        {
            logger.LogWarning("Google OAuth returned no access token");
            throw new MailUnavailableException();
        }

        return result.AccessToken;
    }

    private async Task SendMessageAsync(string accessToken, string raw, CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, SendEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = JsonContent.Create(new { raw });
        using var response = await client.SendAsync(request, token);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning("Gmail rejected verification mail with HTTP {Status}", (int)response.StatusCode);
            throw new MailUnavailableException();
        }

        var receipt = await response.Content.ReadFromJsonAsync<Receipt>(token);
        if (string.IsNullOrWhiteSpace(receipt?.Id))
        {
            logger.LogWarning("Gmail returned no message identifier");
            throw new MailUnavailableException();
        }
    }

    private static string EncodeMessage(string sender, string recipient, string code, bool activation)
    {
        var content = VerificationMessage.Create(code, activation);
        var boundary = $"titan_{Guid.NewGuid():N}";
        var domain = new MailAddress(sender).Host;
        var message = string.Join("\r\n",
            FormattableString.Invariant($"Date: {DateTimeOffset.UtcNow:ddd, dd MMM yyyy HH:mm:ss} +0000"),
            $"Message-ID: <{Guid.NewGuid():N}@{domain}>",
            $"From: Titan Fitness <{sender}>",
            $"To: <{recipient}>",
            $"Subject: {content.Subject}",
            "MIME-Version: 1.0",
            $"Content-Type: multipart/alternative; boundary=\"{boundary}\"",
            "",
            $"--{boundary}",
            EncodePart("text/plain", content.Text),
            $"--{boundary}",
            EncodePart("text/html", content.Html),
            $"--{boundary}--",
            "");
        return Base64Url.EncodeToString(Encoding.UTF8.GetBytes(message));
    }

    private static string EncodePart(string mediaType, string content)
    {
        var bytes = Encoding.UTF8.GetBytes(content.ReplaceLineEndings("\r\n"));
        var encoded = Convert.ToBase64String(bytes, Base64FormattingOptions.InsertLineBreaks);
        return $"Content-Type: {mediaType}; charset=utf-8\r\nContent-Transfer-Encoding: base64\r\n\r\n{encoded}";
    }

    private static bool IsPlainAddress(string address) =>
        !address.Any(char.IsControl) && MailAddress.TryCreate(address, out var parsed) && parsed.Address == address;

    private sealed record GmailSettings
    {
        public string ClientId { get; init; } = "";
        public string ClientSecret { get; init; } = "";
        public string RefreshToken { get; init; } = "";
        public string SenderEmail { get; init; } = "";

        public bool IsValid() =>
            !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret) &&
            !string.IsNullOrWhiteSpace(RefreshToken) && IsPlainAddress(SenderEmail);
    }

    private sealed record TokenResponse([property: JsonPropertyName("access_token")] string? AccessToken);
    private sealed record Receipt(string? Id);
}
