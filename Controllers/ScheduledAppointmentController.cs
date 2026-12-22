using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presnekov_Losev_pr.Context;
using Presnekov_Losev_pr.Entities;

namespace Presnekov_Losev_pr.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduledAppointmentController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ScheduledAppointment>>> GetAll(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
            return BadRequest("Дата начала не может быть позже даты окончания");
        if (!from.HasValue && !to.HasValue)
            return await context.ScheduledAppointments.ToListAsync();

        var appointments = context.ScheduledAppointments.AsQueryable();
        if (from.HasValue)
            appointments = appointments.Where(x => x.AppointmentTimestamp >= from.Value);
        if (to.HasValue)
            appointments = appointments.Where(x => x.AppointmentTimestamp <= to.Value);

        return await appointments.ToListAsync();
    }

    [HttpGet("today")]
    public async Task<ActionResult<IEnumerable<ScheduledAppointment>>> GetAllToday()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return await context.ScheduledAppointments
            .Where(x => DateOnly.FromDateTime(x.AppointmentTimestamp) == today)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> Add(ScheduledAppointment appointment)
    {
        context.ScheduledAppointments.Add(appointment);
        await context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var appointment = await context.ScheduledAppointments.FindAsync(id);
        if (appointment == null)
            return NotFound();

        context.ScheduledAppointments.Remove(appointment);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Edit(int id, ScheduledAppointment appointment)
    {
        if (id != appointment.Id)
            return BadRequest();
        if (await context.ScheduledAppointments.FindAsync(id) == null)
            return NotFound();

        context.ScheduledAppointments.Update(appointment);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
