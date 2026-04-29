// Data/AppDbContext.cs
using Inventario.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Producto> Productos => Set<Producto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Precio).HasPrecision(18, 2);
            entity.HasIndex(p => p.Categoria);

            // Seed data para demo
            entity.HasData(
                new Producto { Id = 1, Nombre = "Laptop Dell XPS", Descripcion = "Laptop 15 pulgadas", Precio = 25000, Stock = 10, Categoria = "Electrónica" },
                new Producto { Id = 2, Nombre = "Mouse Logitech", Descripcion = "Mouse inalámbrico", Precio = 850, Stock = 50, Categoria = "Periféricos" },
                new Producto { Id = 3, Nombre = "Teclado Mecánico", Descripcion = "Teclado RGB switches blue", Precio = 1500, Stock = 30, Categoria = "Periféricos" }
            );
        });
    }
}
