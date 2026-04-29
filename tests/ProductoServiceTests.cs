// tests/ProductoServiceTests.cs
using Inventario.Api.Data;
using Inventario.Api.DTOs;
using Inventario.Api.Models;
using Inventario.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Inventario.Tests;

public class ProductoServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ProductoService _service;

    public ProductoServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // DB aislada por test
            .Options;

        _context = new AppDbContext(options);
        _service = new ProductoService(_context);
    }

    [Fact]
    public async Task CrearAsync_DebeGuardarProducto()
    {
        // Arrange
        var dto = new ProductoCreateDto("Laptop Test", "Descripción", 20000m, 5, "Electrónica");

        // Act
        var resultado = await _service.CrearAsync(dto);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal("Laptop Test", resultado.Nombre);
        Assert.Equal(1, await _context.Productos.CountAsync());
    }

    [Fact]
    public async Task ObtenerPorIdAsync_ProductoInexistente_DebeRetornarNull()
    {
        // Act
        var resultado = await _service.ObtenerPorIdAsync(999);

        // Assert
        Assert.Null(resultado);
    }

    [Fact]
    public async Task EliminarAsync_DebeSoftDelete()
    {
        // Arrange
        var producto = new Producto { Nombre = "Para eliminar", Precio = 100, Stock = 1, Categoria = "Test", Descripcion = "" };
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        // Act
        var eliminado = await _service.EliminarAsync(producto.Id);

        // Assert
        Assert.True(eliminado);
        var enDb = await _context.Productos.FindAsync(producto.Id);
        Assert.False(enDb!.Activo); // debe estar inactivo, no borrado
    }

    [Fact]
    public async Task BuscarAsync_DebeRetornarCoincidencias()
    {
        // Arrange
        _context.Productos.AddRange(
            new Producto { Nombre = "Mouse Gamer", Precio = 500, Stock = 10, Categoria = "Periféricos", Descripcion = "" },
            new Producto { Nombre = "Teclado Gamer", Precio = 800, Stock = 5, Categoria = "Periféricos", Descripcion = "" },
            new Producto { Nombre = "Monitor", Precio = 5000, Stock = 3, Categoria = "Pantallas", Descripcion = "" }
        );
        await _context.SaveChangesAsync();

        // Act
        var resultados = await _service.BuscarAsync("Gamer");

        // Assert
        Assert.Equal(2, resultados.Count());
    }

    public void Dispose() => _context.Dispose();
}
