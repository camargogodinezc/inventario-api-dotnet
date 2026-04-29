// Services/IProductoService.cs
using Inventario.Api.DTOs;

namespace Inventario.Api.Services;

public interface IProductoService
{
    Task<PagedResult<ProductoResponseDto>> ObtenerTodosAsync(int pagina, int tamaño, string? categoria);
    Task<ProductoResponseDto?> ObtenerPorIdAsync(int id);
    Task<ProductoResponseDto> CrearAsync(ProductoCreateDto dto);
    Task<ProductoResponseDto?> ActualizarAsync(int id, ProductoUpdateDto dto);
    Task<bool> EliminarAsync(int id);
    Task<IEnumerable<ProductoResponseDto>> BuscarAsync(string termino);
}

// ─────────────────────────────────────────────────────────────────────
// Services/ProductoService.cs
using Inventario.Api.Data;
using Inventario.Api.DTOs;
using Inventario.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Api.Services;

public class ProductoService : IProductoService
{
    private readonly AppDbContext _context;

    public ProductoService(AppDbContext context) => _context = context;

    public async Task<PagedResult<ProductoResponseDto>> ObtenerTodosAsync(int pagina, int tamaño, string? categoria)
    {
        var query = _context.Productos.Where(p => p.Activo);

        if (!string.IsNullOrEmpty(categoria))
            query = query.Where(p => p.Categoria == categoria);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(p => p.CreadoEn)
            .Skip((pagina - 1) * tamaño)
            .Take(tamaño)
            .Select(p => ToDto(p))
            .ToListAsync();

        return new PagedResult<ProductoResponseDto>(items, total, pagina, tamaño);
    }

    public async Task<ProductoResponseDto?> ObtenerPorIdAsync(int id)
    {
        var p = await _context.Productos.FindAsync(id);
        return p is null ? null : ToDto(p);
    }

    public async Task<ProductoResponseDto> CrearAsync(ProductoCreateDto dto)
    {
        var producto = new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Stock = dto.Stock,
            Categoria = dto.Categoria,
        };
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return ToDto(producto);
    }

    public async Task<ProductoResponseDto?> ActualizarAsync(int id, ProductoUpdateDto dto)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto is null) return null;

        if (dto.Nombre is not null)      producto.Nombre = dto.Nombre;
        if (dto.Descripcion is not null) producto.Descripcion = dto.Descripcion;
        if (dto.Precio is not null)      producto.Precio = dto.Precio.Value;
        if (dto.Stock is not null)       producto.Stock = dto.Stock.Value;
        if (dto.Categoria is not null)   producto.Categoria = dto.Categoria;
        if (dto.Activo is not null)      producto.Activo = dto.Activo.Value;

        producto.ActualizadoEn = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return ToDto(producto);
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto is null) return false;

        producto.Activo = false; // soft delete
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ProductoResponseDto>> BuscarAsync(string termino)
    {
        return await _context.Productos
            .Where(p => p.Activo && (p.Nombre.Contains(termino) || p.Descripcion.Contains(termino)))
            .Select(p => ToDto(p))
            .ToListAsync();
    }

    private static ProductoResponseDto ToDto(Producto p) => new(
        p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock, p.Categoria, p.Activo, p.CreadoEn
    );
}
