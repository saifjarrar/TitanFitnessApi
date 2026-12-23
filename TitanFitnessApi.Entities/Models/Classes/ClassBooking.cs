using TitanFitnessApi.Models.Members;

namespace TitanFitnessApi.Models.Classes;

public sealed class ClassBooking
{
    public required string FitnessClassId { get; set; }
    public FitnessClass Session { get; set; } = null!;
    public required string MemberId { get; set; }
    public Member Member { get; set; } = null!;
}
