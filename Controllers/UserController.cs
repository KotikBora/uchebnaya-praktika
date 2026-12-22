using Microsoft.AspNetCore.Mvc;
using Presnekov_Losev_pr.Entities;
using Presnekov_Losev_pr.Context;
using Microsoft.EntityFrameworkCore;

namespace Presnekov_Losev_pr.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(AppDbContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAll([FromQuery] string? fullName)
        {
            var users = _context.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(fullName))
                users = users.Where(x =>
                    (x.LastName + " " + x.FirstName + " " + (x.MiddleName ?? "")).Contains(fullName));

            return await users.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Add(User user)
        {
            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, User user)
        {
            if (id != user.Id)
                return BadRequest();

            var existedUser = await _context.Users.FindAsync(id);
            if (existedUser == null)
                return NotFound();

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}