using System.ComponentModel.DataAnnotations;
using TitanFitnessApi.Models.Trainers;

namespace TitanFitnessApi.Models.Classes;

public class FitnessClass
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

    [Required]
    [MaxLength(150)]
    public string Trainer { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? TrainerId { get; set; }
    public Trainer? Instructor { get; set; }

    [Required]
    [MaxLength(100)]
    public string Studio { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public int Capacity { get; set; }

    public int Duration { get; set; }

    [Required]
    [MaxLength(20)]
    public FitnessClassStatus Status { get; set; }

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public int Enrolled { get; set; }

    public int Waitlist { get; set; }
}
