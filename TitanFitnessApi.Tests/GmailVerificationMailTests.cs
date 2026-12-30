using System.Buffers.Text;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using TitanFitnessApi.Access;
using Xunit;

namespace TitanFitnessApi.Tests;

public sealed class GmailVerificationMailTests
{
    private const string Recipient = "manager@example.invalid";
    private const string Sender = "portal@example.invalid";
    private const string TestCode = "012345";

    [Theory]
    [InlineData(true, "activate your manager account")]
    [InlineData(false, "change your manager password")]
    public async Task SendsBrandedVerificationCodeAsync(bool activation, string purpose)
    {
        using var client = new HttpClient(new TestHandler(async (request, token) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            if (request.RequestUri?.AbsoluteUri == "https://oauth2.googleapis.com/token")
            {
                Assert.Null(request.Headers.Authorization);
                var form = await request.Content!.ReadAsStringAsync(token);
                Assert.Contains("client_id=test-client", form);
                Assert.Contains("client_secret=test-secret", form);
                Assert.Contains("grant_type=refresh_token", form);
                Assert.Contains("refresh_token=test%2Brefresh", form);
                return TokenResponse();
            }

            Assert.Equal("https://gmail.googleapis.com/gmail/v1/users/me/messages/send", request.RequestUri?.AbsoluteUri);
            Assert.Equal("Bearer test-only", request.Headers.Authorization?.ToString());
            using var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(token));
            var raw = body.RootElement.GetProperty("raw").GetString()!;
            Assert.Matches("^[A-Za-z0-9_-]+$", raw);
            var message = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(raw));
            var sections = message.Split("\r\n\r\n", 2);
            var headers = sections[0];
            Assert.Contains($"From: Titan Fitness <{Sender}>", headers);
            Assert.Contains($"To: <{Recipient}>", headers);
            Assert.Contains(activation ? "Subject: Titan Fitness manager invitation" :
                "Subject: Titan Fitness password reset", headers);
            Assert.StartsWith("Date: ", headers);
            Assert.Matches(@"Message-ID: <[a-f0-9]{32}@example\.invalid>", headers);
            Assert.DoesNotContain(TestCode, headers.Split("Subject:")[1].Split("\r\n")[0]);
            Assert.DoesNotContain("test-secret", message);
            const string marker = "multipart/alternative; boundary=\"";
            Assert.Contains(marker, headers);
            var boundary = headers.Split(marker)[1].TrimEnd('"');
            var parts = sections[1].Split("--" + boundary);
            Assert.Equal(4, parts.Length);
            Assert.Equal("--\r\n", parts[3]);
            Assert.Contains("text/plain", parts[1]);
            Assert.Contains("text/html", parts[2]);
            foreach (var part in parts[1..3])
            {
                var encoded = part.Split("\r\n\r\n", 2)[1];
                var content = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
                Assert.Contains(purpose, content);
                Assert.Contains(TestCode, content);
                Assert.Contains("10 minutes", content);
                Assert.Contains(activation ? "invited" : "reset", content);
            }
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new { id = "sent" }) };
        }));

        await Create(client).SendAsync(Recipient, TestCode, activation, default);
    }

    [Theory]
    [InlineData("Gmail:ClientId", "")]
    [InlineData("Gmail:ClientSecret", "")]
    [InlineData("Gmail:RefreshToken", "")]
    [InlineData("Gmail:SenderEmail", "")]
    [InlineData("Gmail:SenderEmail", "bad sender")]
    public async Task InvalidConfigurationStopsBeforeSendingAsync(string setting, string value)
    {
        using var client = new HttpClient(new TestHandler((_, _) => throw new InvalidOperationException()));
        await Assert.ThrowsAsync<MailUnavailableException>(() =>
            Create(client, setting, value).SendAsync(Recipient, TestCode, true, default));
    }

    [Fact]
    public async Task RejectsInjectedMessageHeadersAsync()
    {
        using var client = new HttpClient(new TestHandler((_, _) => throw new InvalidOperationException()));
        await Assert.ThrowsAsync<MailUnavailableException>(() =>
            Create(client).SendAsync(Recipient + "\r\nBcc: other@example.invalid", TestCode, true, default));
    }

    [Theory]
    [InlineData(400, "{}")]
    [InlineData(200, "{}")]
    [InlineData(200, "invalid")]
    public async Task StopsWhenTokenRefreshFailsAsync(int status, string body)
    {
        using var client = new HttpClient(new TestHandler((request, _) =>
        {
            Assert.Equal("oauth2.googleapis.com", request.RequestUri?.Host);
            return Task.FromResult(new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent(body) });
        }));
        await Assert.ThrowsAsync<MailUnavailableException>(() =>
            Create(client).SendAsync(Recipient, TestCode, false, default));
    }

    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(429)]
    [InlineData(503)]
    [InlineData(200)]
    public async Task RejectsErrorsAndMissingReceiptsAsync(int status)
    {
        using var client = new HttpClient(new TestHandler((request, _) => Task.FromResult(
            request.RequestUri?.Host == "oauth2.googleapis.com" ? TokenResponse() :
            new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent("{}") })));
        await Assert.ThrowsAsync<MailUnavailableException>(() =>
            Create(client).SendAsync(Recipient, TestCode, false, default));
    }

    [Fact]
    public async Task ReportsTimeoutAsUnavailableAsync()
    {
        using var client = new HttpClient(new TestHandler((_, _) => throw new TaskCanceledException()));
        await Assert.ThrowsAsync<MailUnavailableException>(() =>
            Create(client).SendAsync(Recipient, TestCode, true, default));
    }

    [Fact]
    public async Task PropagatesCallerCancellationAsync()
    {
        using var client = new HttpClient(new TestHandler((_, token) => throw new OperationCanceledException(token)));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Create(client).SendAsync(Recipient, TestCode, true, new CancellationToken(true)));
    }

    private static HttpResponseMessage TokenResponse() =>
        new(HttpStatusCode.OK) { Content = JsonContent.Create(new { access_token = "test-only" }) };

    private static GmailVerificationMail Create(HttpClient client, string? setting = null, string? value = null)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Gmail:ClientId"] = "test-client",
            ["Gmail:ClientSecret"] = "test-secret",
            ["Gmail:RefreshToken"] = "test+refresh",
            ["Gmail:SenderEmail"] = Sender
        }).Build();
        if (setting is not null)
        {
            config[setting] = value;
        }

        return new GmailVerificationMail(client, config, NullLogger<GmailVerificationMail>.Instance);
    }

    private sealed class TestHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            send(request, token);
    }
}
