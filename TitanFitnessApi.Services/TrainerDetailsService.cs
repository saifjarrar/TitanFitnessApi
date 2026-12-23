using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Trainers;
using TitanFitnessApi.Models.Trainers;

namespace TitanFitnessApi.Services;

public sealed class TrainerDetailsService(AppDBContext db)
{
    public async Task<TrainerItem> GetAsync(string id, CancellationToken token) =>
        TrainerDirectory.ToItem(await FindAsync(id, token));

    public async Task<TrainerItem> SaveAsync(string? id, TrainerInput input, CancellationToken token)
    {
        var email = input.Email.Trim().ToLowerInvariant();
        if (await db.Trainers.AnyAsync(t => t.Email == email && t.Id != id, token))
            throw new PortalException("A trainer with this email already exists.");

        var trainer = id is null ? new Trainer { Id = RecordId.New("t") } : await FindAsync(id, token);
        if (id is null) db.Trainers.Add(trainer);
        trainer.Name = input.Name.Trim();
        trainer.Specialty = input.Specialty.Trim();
        trainer.Branch = input.Branch;
        trainer.Email = email;
        trainer.Phone = input.Phone.Trim();
        trainer.IsActive = input.IsActive;
        await db.SaveChangesAsync(token);
        return TrainerDirectory.ToItem(trainer);
    }

    private async Task<Trainer> FindAsync(string id, CancellationToken token) =>
        await db.Trainers.SingleOrDefaultAsync(t => t.Id == id, token) ?? throw PortalException.NotFound("Trainer");
}
