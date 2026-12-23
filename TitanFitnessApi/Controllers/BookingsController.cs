using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Classes;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/classes/{id}/bookings")]
public sealed class BookingsController(BookingService service) : ControllerBase
{
    [HttpGet]
    public Task<List<string>> Members(string id, CancellationToken token) => service.MemberIdsAsync(id, token);

    [HttpPost("{memberId}")]
    public Task<ClassItem> Book(string id, string memberId, CancellationToken token) =>
        service.BookAsync(id, memberId, token);
}
