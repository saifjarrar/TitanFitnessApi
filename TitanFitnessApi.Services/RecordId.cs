namespace TitanFitnessApi.Services;

internal static class RecordId
{
    public static string New(string prefix) => prefix + Guid.NewGuid().ToString("N")[..(20 - prefix.Length)];
}
