namespace TitanFitnessApi.Services;

public sealed class PortalException(string message, bool missing = false) : Exception(message)
{
    public bool Missing { get; } = missing;

    public static PortalException NotFound(string resource) =>
        new($"{resource} not found.", true);
}
