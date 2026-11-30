using System.ComponentModel.DataAnnotations;
using TitanFitnessApi.Models.Members;

namespace TitanFitnessApi.Models.CheckIns;

public class CheckIn
{
    [Required]
    [MaxLength(20)]
    public string Id { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string MemberId { get; set; } = string.Empty;

    public Member Member { get; set; } = null!;

    public DateTime Date { get; set; }

    public TimeOnly Time { get; set; }

    [Required]
    [MaxLength(100)]
    public string Branch { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;
}
