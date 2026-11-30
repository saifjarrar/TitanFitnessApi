using System.ComponentModel.DataAnnotations;
using TitanFitnessApi.Models.Members;

namespace TitanFitnessApi.Models.Memberships;

public class Subscription
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string MemberId { get; set; } = string.Empty;

    public Member Member { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string PlanId { get; set; } = string.Empty;

    public Plan Plan { get; set; } = null!;

    public decimal Price { get; set; }

    public DateTime EndDate { get; set; }
}
