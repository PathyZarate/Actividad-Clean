using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Infraestructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Entidades
        public DbSet<Persona> persona { get; set; }
        public DbSet<Cliente> cliente { get; set; }
        public DbSet<Vendedor> vendedor { get; set; }
        public DbSet<Producto> producto { get; set; }
        public DbSet<Serie> serie { get; set; }
        public DbSet<Venta> venta { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relación: Cliente → Persona
            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.Persona)
                .WithMany(p => p.Clientes)
                .HasForeignKey(c => c.PersonaId)
                .OnDelete(DeleteBehavior.NoAction);

            // Relación: Vendedor → Persona
            modelBuilder.Entity<Vendedor>()
                .HasOne(v => v.Persona)
                .WithMany()
                .HasForeignKey(v => v.PersonaId)
                .OnDelete(DeleteBehavior.NoAction);

            // Relación: Serie → Producto
            modelBuilder.Entity<Serie>()
                .HasOne(s => s.Producto)
                .WithMany()
                .HasForeignKey(s => s.ProductoId)
                .OnDelete(DeleteBehavior.NoAction);

            // Relación: Venta → Vendedor
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Vendedor)
                .WithMany()
                .HasForeignKey(v => v.VendedorId)
                .OnDelete(DeleteBehavior.NoAction);

            // Relación: Venta → Cliente
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany()
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.NoAction);

            // Relación: Venta → Serie
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Serie)
                .WithMany()
                .HasForeignKey(v => v.SerieId)
                .OnDelete(DeleteBehavior.NoAction);

            base.OnModelCreating(modelBuilder);
        }
    }
}