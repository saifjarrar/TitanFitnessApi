using System.ComponentModel.DataAnnotations;

namespace TitanFitnessApi.Entities.DTOs.CheckIns;

public sealed record VisitInput([Required, MaxLength(20)] string MemberId, DateOnly Date,
    [Required, RegularExpression(@"(?:[01][0-9]|2[0-3]):[0-5][0-9]")] string Time,
    [Required, Branch] string Branch, [MaxLength(500)] string Notes);

public sealed record Visit(string Id, string MemberId, string MemberName, DateOnly Date, string Time,
    string Branch, string Notes);
