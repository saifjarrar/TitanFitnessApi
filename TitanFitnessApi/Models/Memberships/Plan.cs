using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Models.Memberships;

public class Plan
{
    [Required]
    [MaxLength(20)]
    public string Id { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int DurationMonths { get; set; }

    public bool IsPublished { get; set; }

    public int MaxFreezeDays { get; set; }

    public int MaxFreezes { get; set; }

    public int GuestPassQuota { get; set; }

    [Required]
    [MaxLength(100)]
    public string AccessScope { get; set; } = string.Empty;

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
