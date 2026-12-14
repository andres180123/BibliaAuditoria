
using Microsoft.EntityFrameworkCore;
using BibliaAuditoria.Models;

namespace BibliaAuditoria.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Norma> Normas => Set<Norma>();

        public DbSet<CategoriaControl> CategoriasControl =>
            Set<CategoriaControl>();

        public DbSet<ControlAuditoria> ControlesAuditoria =>
            Set<ControlAuditoria>();

        public DbSet<PalabraClave> PalabrasClave =>
            Set<PalabraClave>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Norma>()
                .HasKey(n => n.IdNorma);

            modelBuilder.Entity<CategoriaControl>()
                .HasKey(c => c.IdCategoria);

            modelBuilder.Entity<ControlAuditoria>()
                .HasKey(c => c.IdControl);

            modelBuilder.Entity<PalabraClave>()
                .HasKey(p => p.IdPalabraClave);
        }
    }
}
