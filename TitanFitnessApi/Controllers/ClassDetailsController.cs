using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Classes;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/classes")]
public sealed class ClassDetailsController(ClassDetailsService service) : ControllerBase
{
    [HttpGet("{id}")]
    public Task<ClassItem> Get(string id, CancellationToken token) => service.GetAsync(id, token);

    [HttpPost]
    public async Task<IActionResult> Create(ClassInput input, CancellationToken token)
    {
        var created = await service.SaveAsync(null, input, token);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public Task<ClassItem> Update(string id, ClassInput input, CancellationToken token) =>
        service.SaveAsync(id, input, token);
}
