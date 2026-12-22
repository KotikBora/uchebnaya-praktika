using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presnekov_Losev_pr.Context;
using Presnekov_Losev_pr.Entities;

namespace Presnekov_Losev_pr.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VetController(AppDbContext context) : ControllerBase
{
    [HttpGet("schedule")]
    public async Task<ActionResult<IEnumerable<ScheduledAppointment>>> GetSchedule([FromQuery] int userId)
    {
        return await context.ScheduledAppointments
            .Where(x => x.UserId == userId)
            .ToListAsync();
    }
}
