using Microsoft.EntityFrameworkCore;
using GestaoGastos.Models;
namespace GestaoGastos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Suas tabelas (DbSets)
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Gasto> Gastos { get; set; }
        
    }
}
