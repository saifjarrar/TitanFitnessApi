using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Trainers;
using TitanFitnessApi.Models.Trainers;

namespace TitanFitnessApi.Services;

public sealed class TrainerDirectory(AppDBContext db)
{
    public Task<List<TrainerItem>> ListAsync(CancellationToken token) =>
        db.Trainers.AsNoTracking().OrderBy(t => t.Name).ThenBy(t => t.Id)
            .Select(t => ToItem(t)).ToListAsync(token);

    internal static TrainerItem ToItem(Trainer trainer) => new(trainer.Id, trainer.Name,
        trainer.Specialty, trainer.Branch, trainer.Email, trainer.Phone, trainer.IsActive);
}
