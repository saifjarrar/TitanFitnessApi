using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Trainers;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/trainers")]
public sealed class TrainerDetailsController(TrainerDetailsService service) : ControllerBase
{
    [HttpGet("{id}")]
    public Task<TrainerItem> Get(string id, CancellationToken token) => service.GetAsync(id, token);

    [HttpPost]
    public async Task<IActionResult> Create(TrainerInput input, CancellationToken token)
    {
        var created = await service.SaveAsync(null, input, token);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public Task<TrainerItem> Update(string id, TrainerInput input, CancellationToken token) =>
        service.SaveAsync(id, input, token);
}
