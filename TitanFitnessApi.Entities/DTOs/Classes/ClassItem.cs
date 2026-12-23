namespace TitanFitnessApi.Entities.DTOs.Classes;

public sealed record ClassItem(string Id, string Name, string Branch, string? TrainerId, string Trainer,
    string Studio, DateOnly Date, string StartTime, int Capacity, int Duration, string Status,
    string Description, int Enrolled, int Waitlist);
