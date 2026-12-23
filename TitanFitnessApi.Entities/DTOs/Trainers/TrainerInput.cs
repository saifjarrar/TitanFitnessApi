using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Entities.DTOs.Trainers;

public sealed record TrainerInput(
    [Required, MaxLength(100)] string Name,
    [Required, MaxLength(100)] string Specialty,
    [Required, Branch] string Branch,
    [Required, EmailAddress, MaxLength(150)] string Email,
    [MaxLength(30), ContactPhone] string Phone,
    bool IsActive);
