using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presnekov_Losev_pr.Context;
using Presnekov_Losev_pr.Entities;

namespace Presnekov_Losev_pr.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAll() => await context.Appointments.ToListAsync();

    [HttpPost]
    public async Task<IActionResult> Add(Appointment appointment)
    {
        context.Appointments.Add(appointment);
        await context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var appointment = await context.Appointments.FindAsync(id);
        if (appointment == null)
            return NotFound();

        context.Appointments.Remove(appointment);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Edit(int id, Appointment appointment)
    {
        if (id != appointment.Id)
            return BadRequest();
        if (await context.Appointments.FindAsync(id) == null)
            return NotFound();

        context.Appointments.Update(appointment);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
