using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionAerolinea.Model;
using GestionAerolinea.DA;

namespace GestionAerolinea.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropietariosController : ControllerBase
    {
        private readonly GestionAerolineaDbContext _context;

        public PropietariosController(GestionAerolineaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Propietario>>> Get()
        {
            return await _context.Propietarios.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Propietario>> Get(int id)
        {
            var item = await _context.Propietarios.FindAsync(id);
            return item == null ? NotFound() : item;
        }

        [HttpPost]
        public async Task<ActionResult> Post(Propietario propietario)
        {
            _context.Propietarios.Add(propietario);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Propietario propietario)
        {
            if (id != propietario.IdPropietario) return BadRequest();
            _context.Entry(propietario).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Propietarios.FindAsync(id);
            if (item == null) return NotFound();
            _context.Propietarios.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}