using Luxe.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace Luxe.Api.Controllers
{
    [ApiController]
    [Route("api/sustainability")]
    public class SustainabilityController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SustainabilityController(AppDbContext context) => _context = context;

        [HttpGet]
        public IActionResult GetAll() => Ok(_context.SustainabilityPoints.ToList());
    }
}
