using Microsoft.EntityFrameworkCore;
using MvcCubosPractica.Models;

namespace MvcCubosPractica.Data
{
    public class CubosContext : DbContext
    {
        public CubosContext(DbContextOptions<CubosContext> opt) : base(opt)
        { }

        public DbSet<Cubo> Cubos { get; set; }
        public DbSet<Compra> Compra { get; set; }
    }
}
