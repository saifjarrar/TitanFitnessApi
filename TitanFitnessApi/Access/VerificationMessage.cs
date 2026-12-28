namespace TitanFitnessApi.Access;

internal static class VerificationMessage
{
    public const string Subject = "Titan Fitness | Verification code";

    public static string Render(string code, bool activation)
    {
        var purpose = activation ? "activate your manager account" : "change your manager password";
        return $"""
                <div style="background:#f4f5f7;padding:28px;font:16px Arial;color:#171b21">
                <div style="max-width:480px;margin:auto;background:white;padding:28px;border-radius:18px">
                <b>TITAN <span style="background:#bcf539;padding:4px">FITNESS</span></b>
                <h2>Manager verification</h2><p>Use this code to {purpose}.</p>
                <p style="padding:18px;background:#15181d;color:#bcf539;font-size:32px;letter-spacing:6px;text-align:center">{code}</p>
                <p>Expires in 10 minutes. Never share this code.</p>
                <small>If you did not request this change, ignore this email.</small></div></div>
                """;
    }
}
