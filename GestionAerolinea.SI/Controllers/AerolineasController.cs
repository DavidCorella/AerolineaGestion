using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionAerolinea.Model;
using GestionAerolinea.DA;

namespace GestionAerolinea.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AerolineasController : ControllerBase
    {
        private readonly GestionAerolineaDbContext _context;

        public AerolineasController(GestionAerolineaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aerolinea>>> Get()
        {
            return await _context.Aerolineas.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Aerolinea>> Get(int id)
        {
            var item = await _context.Aerolineas.FindAsync(id);
            return item == null ? NotFound() : item;
        }

        [HttpPost]
        public async Task<ActionResult> Post(Aerolinea aerolinea)
        {
            _context.Aerolineas.Add(aerolinea);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Aerolinea aerolinea)
        {
            if (id != aerolinea.IdAerolinea) return BadRequest();
            _context.Entry(aerolinea).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Aerolineas.FindAsync(id);
            if (item == null) return NotFound();
            _context.Aerolineas.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}