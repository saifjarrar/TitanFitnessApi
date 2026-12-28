using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using TitanFitnessApi.Access;
using Xunit;

namespace TitanFitnessApi.Tests;

public sealed class ResendVerificationMailTests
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
            Assert.Equal("https://api.resend.com/emails", request.RequestUri?.AbsoluteUri);
            Assert.Equal("Bearer test-only", request.Headers.Authorization?.ToString());
            Assert.NotEmpty(request.Headers.UserAgent);
            using var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(token));
            var message = body.RootElement;
            Assert.Equal($"Titan Fitness <{Sender}>", message.GetProperty("from").GetString());
            Assert.Equal(Recipient, Assert.Single(message.GetProperty("to").EnumerateArray()).GetString());
            Assert.DoesNotContain(TestCode, message.GetProperty("subject").GetString());
            var html = message.GetProperty("html").GetString();
            Assert.Contains(purpose, html);
            Assert.Contains(TestCode, html);
            Assert.Contains("10 minutes", html);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new { id = "sent" }) };
        }));

        await Create(client).SendAsync(Recipient, TestCode, activation, default);
    }

    [Theory]
    [InlineData("", Sender)]
    [InlineData("test-only", "")]
    [InlineData("test-only", "bad sender")]
    public async Task InvalidConfigurationStopsBeforeSendingAsync(string key, string sender)
    {
        using var client = new HttpClient(new TestHandler((_, _) => throw new InvalidOperationException()));
        await Assert.ThrowsAsync<MailUnavailableException>(() =>
            Create(client, key, sender).SendAsync(Recipient, TestCode, true, default));
    }

    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(429)]
    [InlineData(503)]
    [InlineData(200)]
    public async Task RejectsErrorsAndMissingReceiptsAsync(int status)
    {
        using var client = new HttpClient(new TestHandler((_, _) => Task.FromResult(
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

    private static ResendVerificationMail Create(HttpClient client, string key = "test-only", string sender = Sender)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["RESEND_API_KEY"] = key,
            ["RESEND_FROM"] = sender
        }).Build();
        return new ResendVerificationMail(client, config, NullLogger<ResendVerificationMail>.Instance);
    }

    private sealed class TestHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            send(request, token);
    }
}
