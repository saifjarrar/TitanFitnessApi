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
        var purpose = activation ? "activate your manager account" : "change your manager password";
        using var message = new MailMessage
        {
            From = new MailAddress(from, "Titan Fitness"),
            Subject = "Titan Fitness | Verification code",
            IsBodyHtml = true,
            Body = $"""
                <div style="background:#f4f5f7;padding:28px;font:16px Arial;color:#171b21">
                <div style="max-width:480px;margin:auto;background:white;padding:28px;border-radius:18px">
                <b>TITAN <span style="background:#bcf539;padding:4px">FITNESS</span></b>
                <h2>Manager verification</h2><p>Use this code to {purpose}.</p>
                <p style="padding:18px;background:#15181d;color:#bcf539;font-size:32px;letter-spacing:6px;text-align:center">{code}</p>
                <p>Expires in 10 minutes. Never share this code.</p>
                <small>If you did not request this change, ignore this email.</small></div></div>
                """
        };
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
