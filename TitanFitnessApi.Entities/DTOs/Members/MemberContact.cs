using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Entities.DTOs.Members;

public sealed record MemberContact([Required, MaxLength(100)] string Name,
    [Required, EmailAddress, MaxLength(150)] string Email, [MaxLength(30), ContactPhone] string Phone,
    [MaxLength(250)] string Address, [Required, Branch] string Branch);
