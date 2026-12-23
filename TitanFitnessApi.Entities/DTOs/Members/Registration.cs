using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Entities.DTOs.Members;

public sealed record Registration([Required, MaxLength(100)] string Name,
    [Required, EmailAddress, MaxLength(150)] string Email,
    [Required, Branch] string Branch, [Required, MaxLength(20)] string PlanId);
