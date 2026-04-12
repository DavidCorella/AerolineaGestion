using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionAerolinea.Model;
using GestionAerolinea.DA; 
namespace GestionAerolinea.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AvionesController : ControllerBase
    {
        private readonly GestionAerolineaDbContext _context;

        public AvionesController(GestionAerolineaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Avion>>> Get() => await _context.Aviones.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Avion>> Get(int id)
        {
            var avion = await _context.Aviones.FindAsync(id);
            return avion == null ? NotFound() : avion;
        }

        [HttpPost]
        public async Task<ActionResult> Post(Avion avion)
        {
            _context.Aviones.Add(avion);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Avion avion)
        {
            if (id != avion.IdAvion) return BadRequest();
            _context.Entry(avion).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var avion = await _context.Aviones.FindAsync(id);
            if (avion == null) return NotFound();
            _context.Aviones.Remove(avion);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}