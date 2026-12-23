namespace TitanFitnessApi.Entities.DTOs.Trainers;

public sealed record TrainerItem(string Id, string Name, string Specialty, string Branch,
    string Email, string Phone, bool IsActive);
