using Luxe.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace Luxe.Api.Controllers
{
    [ApiController]
    [Route("api/faqs")]
    public class FaqController : ControllerBase
    {
        private readonly AppDbContext _context;
        public FaqController(AppDbContext context) => _context = context;

        [HttpGet]
        public IActionResult GetAll() => Ok(_context.Faqs.ToList());

        [HttpGet("category/{category}")]
        public IActionResult GetByCategory(string category)
        {
            var faqs = _context.Faqs.Where(f => f.Category.ToLower() == category.ToLower()).ToList();
            return Ok(faqs);
        }
    }
}
