// DTOs/ProductoDtos.cs
using System.ComponentModel.DataAnnotations;

namespace Inventario.Api.DTOs;

public record ProductoCreateDto(
    [Required][MaxLength(200)] string Nombre,
    string Descripcion,
    [Range(0.01, double.MaxValue)] decimal Precio,
    [Range(0, int.MaxValue)] int Stock,
    [Required] string Categoria
);

public record ProductoUpdateDto(
    [MaxLength(200)] string? Nombre,
    string? Descripcion,
    [Range(0.01, double.MaxValue)] decimal? Precio,
    [Range(0, int.MaxValue)] int? Stock,
    string? Categoria,
    bool? Activo
);

public record ProductoResponseDto(
    int Id,
    string Nombre,
    string Descripcion,
    decimal Precio,
    int Stock,
    string Categoria,
    bool Activo,
    DateTime CreadoEn
);

public record PagedResult<T>(
    IEnumerable<T> Items,
    int Total,
    int Pagina,
    int TamañoPagina
);
