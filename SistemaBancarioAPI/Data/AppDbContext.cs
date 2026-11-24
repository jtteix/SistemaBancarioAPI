using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Conta> Contas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}