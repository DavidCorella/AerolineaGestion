using Microsoft.EntityFrameworkCore;
using GestionAerolinea.Model;

namespace GestionAerolinea.DA
{
    public class GestionAerolineaDbContext : DbContext
    {
        public GestionAerolineaDbContext(DbContextOptions<GestionAerolineaDbContext> options) : base(options) { }
        public DbSet<Propietario> Propietarios { get; set; }
        public DbSet<Aerolinea> Aerolineas { get; set; }
        public DbSet<Avion> Aviones { get; set; }
    }
}