using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text.Json;

namespace TitanFitnessApi.Access;

public sealed class ResendVerificationMail(
    HttpClient client,
    IConfiguration configuration,
    ILogger<ResendVerificationMail> logger) : IVerificationMail
{
    public async Task SendAsync(string recipient, string code, bool activation, CancellationToken token)
    {
        var key = configuration["RESEND_API_KEY"]?.Trim();
        var sender = configuration["RESEND_FROM"]?.Trim();
        if (string.IsNullOrWhiteSpace(key) || key.Any(char.IsWhiteSpace) ||
            !MailAddress.TryCreate(sender, out var address) || address.Address != sender)
        {
            logger.LogError("Check RESEND_API_KEY and RESEND_FROM in the API environment");
            throw new MailUnavailableException();
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.resend.com/emails");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        request.Headers.UserAgent.ParseAdd("TitanFitness/1.0");
        request.Content = JsonContent.Create(new
        {
            from = $"Titan Fitness <{sender}>",
            to = new[] { recipient },
            subject = VerificationMessage.Subject,
            html = VerificationMessage.Render(code, activation)
        });

        try
        {
            using var response = await client.SendAsync(request, token);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Resend rejected verification mail with HTTP {Status}", (int)response.StatusCode);
                throw new MailUnavailableException();
            }

            var receipt = await response.Content.ReadFromJsonAsync<Receipt>(token);
            if (string.IsNullOrWhiteSpace(receipt?.Id))
            {
                logger.LogWarning("Resend returned no email identifier");
                throw new MailUnavailableException();
            }
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("Resend timed out while sending verification mail");
            throw new MailUnavailableException();
        }
        catch (Exception error) when (error is HttpRequestException or JsonException or IOException)
        {
            // Provider response bodies and request data can contain private information.
            logger.LogWarning("Resend delivery failed with {FailureType}", error.GetType().Name);
            throw new MailUnavailableException();
        }
    }

    private sealed record Receipt(string? Id);
}
