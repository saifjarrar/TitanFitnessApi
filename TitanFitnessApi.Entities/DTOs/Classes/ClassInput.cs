using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Entities.DTOs.Classes;

public sealed record ClassInput([Required, MaxLength(100)] string Name,
    [Required, Branch] string Branch, [Required, MaxLength(20)] string TrainerId,
    [Required, MaxLength(100)] string Studio, DateOnly Date,
    [Required, RegularExpression(@"(?:[01][0-9]|2[0-3]):[0-5][0-9]")] string StartTime,
    [Range(1, int.MaxValue)] int Capacity, [AllowedValues(30, 45, 60)] int Duration,
    [MaxLength(1000)] string Description);
