using System.ComponentModel.DataAnnotations;
using TitanFitnessApi.Models.CheckIns;
using TitanFitnessApi.Models.Memberships;

namespace TitanFitnessApi.Models.Members;

public class Member
{
    [Required]
    [MaxLength(20)]
    public string Id { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Branch { get; set; } = string.Empty;

    public MemberStatus Status { get; set; }

    public DateTime JoinedDate { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Address { get; set; } = string.Empty;

    public int FreezesUsed { get; set; }

    public int GuestPassesUsed { get; set; }

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    public ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
}
