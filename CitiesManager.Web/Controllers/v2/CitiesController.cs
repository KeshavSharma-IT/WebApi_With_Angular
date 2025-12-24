using Asp.Versioning;
using CitiesManager.Infrastructure.DatabaseContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CitiesManager.Web.Controllers.v2
{
    //[Route("api/[controller]")]
    //[ApiController]
    [ApiVersion("2.0")]
    public class CitiesController : CoustomControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/<CitiesController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<string?>>> GetCities()
        {
            var cities = await _context.Cities
             .OrderBy(temp => temp.CityName)
             .Select(temp => temp.CityName)
             .ToListAsync();
            return cities;
        }


    }
}
