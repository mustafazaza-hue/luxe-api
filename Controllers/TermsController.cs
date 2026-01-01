using Luxe.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace Luxe.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TermsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TermsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetTerms()
        {
            var terms = _context.TermsOfServices
                .OrderByDescending(t => t.LastUpdated)
                .FirstOrDefault();
            return Ok(terms);
        }
    }

}
