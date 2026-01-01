using Luxe.Api.Data;
using Luxe.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Luxe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminUsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminUsersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/AdminUsers
        [HttpGet]
        public async Task<IActionResult> GetAdminUsers()
        {
            var users = await _context.AdminUsers.ToListAsync();
            return Ok(users);
        }

        // GET: api/AdminUsers/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdminUser(int id)
        {
            var user = await _context.AdminUsers.FindAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // POST: api/AdminUsers
        [HttpPost]
        public async Task<IActionResult> CreateAdminUser(AdminUser user)
        {
            _context.AdminUsers.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAdminUser), new { id = user.Id }, user);
        }

        // PUT: api/AdminUsers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdminUser(int id, AdminUser user)
        {
            if (id != user.Id) return BadRequest();
            
            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return NoContent();
        }

        // DELETE: api/AdminUsers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdminUser(int id)
        {
            var user = await _context.AdminUsers.FindAsync(id);
            if (user == null) return NotFound();
            
            _context.AdminUsers.Remove(user);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "تم الحذف بنجاح" });
        }

        // POST: api/AdminUsers/Login
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.Password == dto.Password);
            
            if (user == null) return Unauthorized("بيانات الدخول غير صحيحة");
            
            return Ok(new { message = "تم تسجيل الدخول بنجاح", user });
        }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}