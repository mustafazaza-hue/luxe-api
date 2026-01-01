using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Luxe.Api.Data;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AchievementsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AchievementsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Achievements
        [HttpGet]
        public async Task<IActionResult> GetAchievements()
        {
            var achievements = await _context.Achievements.ToListAsync();
            return Ok(achievements);
        }

        // GET: api/Achievements/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAchievement(int id)
        {
            var achievement = await _context.Achievements.FindAsync(id);
            if (achievement == null) return NotFound();
            return Ok(achievement);
        }

        // POST: api/Achievements
        [HttpPost]
        public async Task<IActionResult> CreateAchievement(Achievement achievement)
        {
            _context.Achievements.Add(achievement);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAchievement), new { id = achievement.Id }, achievement);
        }

        // PUT: api/Achievements/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAchievement(int id, Achievement achievement)
        {
            if (id != achievement.Id) return BadRequest();
            
            _context.Entry(achievement).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // DELETE: api/Achievements/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAchievement(int id)
        {
            var achievement = await _context.Achievements.FindAsync(id);
            if (achievement == null) return NotFound();
            
            _context.Achievements.Remove(achievement);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "تم الحذف بنجاح" });
        }
    }
}