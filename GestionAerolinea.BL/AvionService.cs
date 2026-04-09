///
using GestionAerolinea.DA;
using GestionAerolinea.Model;
using Microsoft.EntityFrameworkCore;

namespace GestionAerolinea.BL
{
    public class AvionService
    {
        private readonly GestionAerolineaDbContext _context;
        public AvionService(GestionAerolineaDbContext context) { _context = context; }

        public async Task<List<Avion>> ObtenerTodos() => await _context.Aviones.ToListAsync();
        public async Task<bool> Agregar(Avion avion)
        {
            _context.Aviones.Add(avion);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}