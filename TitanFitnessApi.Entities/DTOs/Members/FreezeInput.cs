using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Entities.DTOs.Members;

public sealed record FreezeInput(DateOnly StartDate, [Range(1, 36500)] int Days,
    [Required, MaxLength(100)] string Reason, [MaxLength(500)] string Notes);
