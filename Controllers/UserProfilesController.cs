using Luxe.Api.Data;
using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfilesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserProfilesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/UserProfiles
        [HttpGet]
        public async Task<IActionResult> GetUserProfiles()
        {
            var profiles = await _context.UserProfiles.ToListAsync();
            return Ok(profiles);
        }

        // GET: api/UserProfiles/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserProfile(int id)
        {
            var profile = await _context.UserProfiles.FindAsync(id);
            if (profile == null) return NotFound();
            
            // جلب عناوين المستخدم
            var addresses = await _context.UserAddresses
                .Where(a => a.UserProfileId == id)
                .ToListAsync();
            
            // جلب طرق الدفع
            var paymentMethods = await _context.UserPaymentMethods
                .Where(p => p.UserProfileId == id)
                .ToListAsync();
            
            return Ok(new
            {
                profile,
                Addresses = addresses,
                PaymentMethods = paymentMethods
            });
        }

        // POST: api/UserProfiles
        [HttpPost]
        public async Task<IActionResult> CreateUserProfile(UserProfile profile)
        {
            _context.UserProfiles.Add(profile);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUserProfile), new { id = profile.Id }, profile);
        }

        // PUT: api/UserProfiles/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserProfile(int id, UserProfile profile)
        {
            if (id != profile.Id) return BadRequest();
            
            _context.Entry(profile).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // DELETE: api/UserProfiles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserProfile(int id)
        {
            var profile = await _context.UserProfiles.FindAsync(id);
            if (profile == null) return NotFound();
            
            _context.UserProfiles.Remove(profile);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "تم الحذف بنجاح" });
        }
    }
}