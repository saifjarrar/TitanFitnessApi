namespace TitanFitnessApi.Access;

internal sealed record VerificationMessage(string Subject, string Introduction, string Code, string Guidance)
{
    public static VerificationMessage Create(string code, bool activation) =>
        activation
            ? new("Titan Fitness manager invitation",
                "You have been invited to manage Titan Fitness. Use this code to activate your manager account in the staff portal.",
                code, "If you were not expecting an invitation, ignore this email.")
            : new("Titan Fitness password reset",
                "A password reset was requested in the Titan Fitness staff portal. Use this code to change your manager password.",
                code, "If you did not request a reset, ignore this email. Your password has not changed.");

    private const string Expiry = "This code expires in 10 minutes. Never share it with anyone.";

    public string Text => string.Join("\r\n\r\n", Introduction, Code, Expiry, Guidance, "Titan Fitness");

    public string Html => $"""
        <div style="background:#f4f5f7;padding:24px;font:16px Arial;color:#171b21">
        <div style="max-width:480px;margin:auto;background:white;padding:24px;border-radius:18px">
        <b>TITAN <span style="background:#bcf539;padding:4px">FITNESS</span></b>
        <h2>{Subject}</h2><p>{Introduction}</p>
        <p style="padding:16px;background:#15181d;color:#bcf539;font-size:30px;letter-spacing:5px;text-align:center">{Code}</p>
        <p>{Expiry}</p><small>{Guidance}</small></div></div>
        """;
}
