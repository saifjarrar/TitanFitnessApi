
using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Models;

public class Plan
{
    [Required]
    [MaxLength(20)]
    public string Id { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int DurationInMonths { get; set; }

    public bool IsPublished { get; set; }

    public int MaximumFreezeDays { get; set; }

    public int MaximumFreezes { get; set; }

    public int GuestPassLimit { get; set; }

    [Required]
    [MaxLength(100)]
    public string AccessLevel { get; set; } = string.Empty;
}
