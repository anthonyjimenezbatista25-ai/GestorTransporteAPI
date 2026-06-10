using Microsoft.EntityFrameworkCore;
using GestorTransporteAPI.Models;

namespace GestorTransporteAPI.Context
{
    public class TransporteContext : DbContext
    {
        public TransporteContext(DbContextOptions<TransporteContext> options) : base(options) { }

        public DbSet<Chofer> Choferes { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
    }
}