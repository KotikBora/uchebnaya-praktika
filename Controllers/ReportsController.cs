using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presnekov_Losev_pr.Context;

namespace Presnekov_Losev_pr.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(AppDbContext context) : ControllerBase
{
    [HttpGet("income")]
    public async Task<ActionResult<float>> GetTotalIncome([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
            return BadRequest("Дата начала не может быть позже даты окончания");

        var appointments = context.Appointments
            .Where(x => x.Schedule != null)
            .AsQueryable();

        if (from.HasValue)
            appointments = appointments.Where(x => x.Schedule.AppointmentTimestamp >= from.Value);
        if (to.HasValue)
            appointments = appointments.Where(x => x.Schedule.AppointmentTimestamp <= to.Value);

        return (float)await appointments.SumAsync(x => (double)x.Schedule.Service.Price);
    }
}
