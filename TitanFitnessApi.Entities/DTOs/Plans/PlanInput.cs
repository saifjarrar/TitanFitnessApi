using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Entities.DTOs.Plans;

public sealed record PlanInput(
    [Required, MaxLength(100)] string Name,
    [Range(typeof(decimal), "0.01", "9999999999999999.99")] decimal Price,
    [Range(1, 1200)] int DurationMonths,
    bool IsPublished,
    [Range(0, 36500)] int MaxFreezeDays,
    [Range(0, int.MaxValue)] int MaxFreezes,
    [Range(0, int.MaxValue)] int GuestPassQuota,
    [Required, AllowedValues("All Branches", "Downtown Only")] string AccessScope);
