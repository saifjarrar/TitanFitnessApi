using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Models.Memberships;

public sealed class MembershipFreeze
{
    public int Id { get; set; }
    public int SubscriptionId { get; set; }
    public Subscription Subscription { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public int Days { get; set; }
    [MaxLength(100)] public required string Reason { get; set; }
    [MaxLength(500)] public string Notes { get; set; } = "";
}
