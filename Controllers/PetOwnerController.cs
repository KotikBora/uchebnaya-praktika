using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presnekov_Losev_pr.Context;
using Presnekov_Losev_pr.Entities;

namespace Presnekov_Losev_pr.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetOwnerController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PetOwner>>> GetAll([FromQuery] string? fullName)
    {
        var owners = context.PetOwners.AsQueryable();
        if (!string.IsNullOrWhiteSpace(fullName))
            owners = owners.Where(x =>
                (x.LastName + " " + x.FirstName + " " + (x.MiddleName ?? "")).Contains(fullName));

        return await owners.ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> Add(PetOwner owner)
    {
        context.PetOwners.Add(owner);
        await context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var owner = await context.PetOwners.FindAsync(id);
        if (owner == null)
            return NotFound();

        context.PetOwners.Remove(owner);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Edit(int id, PetOwner owner)
    {
        if (id != owner.Id)
            return BadRequest();
        if (await context.PetOwners.FindAsync(id) == null)
            return NotFound();

        context.PetOwners.Update(owner);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
