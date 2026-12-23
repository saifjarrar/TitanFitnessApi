using TitanFitnessApi.Entities.Common;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Trainers;
using TitanFitnessApi.Models.Trainers;

namespace TitanFitnessApi.Services;

public sealed class TrainerDirectory(AppDBContext db)
{
    public async Task<PagedResult<TrainerItem>> ListAsync(DirectoryQuery query, CancellationToken token)
    {
        var trainers = db.Trainers.AsNoTracking();
        if (query.Search?.Trim() is { Length: > 0 } term)
            trainers = trainers.Where(t => t.Name.Contains(term) || t.Email.Contains(term) || t.Id.Contains(term));
        if (!string.IsNullOrEmpty(query.Branch))
            trainers = trainers.Where(t => t.Branch == query.Branch);
        if (!string.IsNullOrEmpty(query.Status))
        {
            if (query.Status is not ("Active" or "Inactive"))
                throw new PortalException("Select a valid trainer status.");
            trainers = trainers.Where(t => t.IsActive == (query.Status == "Active"));
        }

        var total = await trainers.CountAsync(token);
        var items = await trainers.OrderBy(t => t.Name).ThenBy(t => t.Id)
            .Skip(query.Offset).Take(query.PageSize).Select(t => ToItem(t)).ToListAsync(token);
        return new(items, total);
    }

    internal static TrainerItem ToItem(Trainer trainer) => new(trainer.Id, trainer.Name,
        trainer.Specialty, trainer.Branch, trainer.Email, trainer.Phone, trainer.IsActive);
}
