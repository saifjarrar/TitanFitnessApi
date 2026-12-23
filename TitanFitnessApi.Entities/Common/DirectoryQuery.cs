using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Entities.Common;

public sealed class DirectoryQuery
{
    [Range(1, 10000000)]
    public int Page { get; init; } = 1;

    [Range(1, 200)]
    public int PageSize { get; init; } = 5;

    [MaxLength(150)]
    public string? Search { get; init; }
    public string? Branch { get; init; }
    public string? Status { get; init; }
    public int Offset => (Page - 1) * PageSize;
}
