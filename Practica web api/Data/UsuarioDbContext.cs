using Practica_web_api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Practica_web_api.Data
{
    public class UsuarioDbContext : IdentityDbContext<ApplicationUser>
    {
        public UsuarioDbContext(DbContextOptions<UsuarioDbContext> options)
        : base(options)
        {
        }
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Proveedor> Proveedores => Set<Proveedor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {

            });

            modelBuilder.Entity<Proveedor>(entity =>
            {
                entity.Property(p => p.Nombre).HasMaxLength(100);
                entity.Property(p => p.Telefono).HasMaxLength(20);
            });
        }
    }
}
