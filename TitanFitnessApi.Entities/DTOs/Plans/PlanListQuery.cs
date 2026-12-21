namespace TitanFitnessApi.Entities.DTOs.Plans;

public sealed record PlanListQuery(
    string? Search = null,
    int? DurationMonths = null,
    string? AccessScope = null,
    bool? IsPublished = null,
    int Page = 1,
    int PageSize = 5);
