namespace TitanFitnessApi.Entities.DTOs.Plans;

public sealed record PlanListItem(
    string Id,
    string Name,
    decimal Price,
    int DurationMonths,
    bool IsPublished,
    int MaxFreezeDays,
    int MaxFreezes,
    int GuestPassQuota,
    string AccessScope);
