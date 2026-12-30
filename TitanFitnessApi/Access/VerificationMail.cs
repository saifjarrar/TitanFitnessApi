using System.Net;
using System.Net.Mail;

namespace TitanFitnessApi.Access;

public interface IVerificationMail
{
    Task SendAsync(string recipient, string code, bool activation, CancellationToken token);
}

public sealed class VerificationMail(IConfiguration config, IWebHostEnvironment environment) : IVerificationMail
{
    public async Task SendAsync(string recipient, string code, bool activation, CancellationToken token)
    {
        var host = config["Mail:Host"];
        var from = config["Mail:From"];
        var user = config["Mail:User"];
        var password = config["Mail:Password"];
        var local = environment.IsDevelopment() && host is "localhost" or "127.0.0.1";
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from) ||
            (!local && (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))))
            throw new MailUnavailableException();

        using var smtp = new SmtpClient(host, config.GetValue("Mail:Port", 587))
        {
            EnableSsl = !local,
            UseDefaultCredentials = false
        };
        if (!local) smtp.Credentials = new NetworkCredential(user, password);
        var content = VerificationMessage.Create(code, activation);
        using var message = new MailMessage
        {
            From = new MailAddress(from, "Titan Fitness"),
            Subject = content.Subject,
            Body = content.Text
        };
        message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(
            content.Html, System.Text.Encoding.UTF8, "text/html"));
        message.To.Add(recipient);
        try
        {
            await smtp.SendMailAsync(message, token);
        }
        catch (SmtpException)
        {
            throw new MailUnavailableException();
        }
    }
}

public sealed class MailUnavailableException : Exception;
