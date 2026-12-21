namespace TitanFitnessApi.Entities.Common;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Total);
