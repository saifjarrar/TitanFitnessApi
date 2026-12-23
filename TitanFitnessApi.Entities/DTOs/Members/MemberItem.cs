namespace TitanFitnessApi.Entities.DTOs.Members;

public sealed record MemberItem(string Id, string Name, string Email, string Phone,
    string Address, string Branch, string Status, DateOnly JoinedDate,
    string? PlanId, string PlanName, decimal PlanPrice, DateOnly? PlanEndDate,
    int MaxFreezes, int MaxFreezeDays, int FreezesUsed, int GuestPassQuota, int GuestPassesUsed,
    FreezeInput? Freeze, DateOnly? LastVisitDate = null, TimeOnly? LastVisitTime = null);
