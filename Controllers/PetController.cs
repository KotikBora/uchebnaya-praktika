using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presnekov_Losev_pr.Context;
using Presnekov_Losev_pr.Entities;

namespace Presnekov_Losev_pr.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pet>>> GetAll() => await context.Pets.ToListAsync();

    [HttpPost]
    public async Task<IActionResult> Add(Pet pet)
    {
        context.Pets.Add(pet);
        await context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await context.Pets.FindAsync(id);
        if (pet == null)
            return NotFound();

        context.Pets.Remove(pet);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Edit(int id, Pet pet)
    {
        if (id != pet.Id)
            return BadRequest();
        if (await context.Pets.FindAsync(id) == null)
            return NotFound();

        context.Pets.Update(pet);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
