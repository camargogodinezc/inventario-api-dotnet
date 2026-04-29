// Controllers/ProductosController.cs
using Inventario.Api.DTOs;
using Inventario.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service) => _service = service;

    /// <summary>Obtiene productos con paginación y filtro por categoría</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductoResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerTodos(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamaño = 10,
        [FromQuery] string? categoria = null)
    {
        var resultado = await _service.ObtenerTodosAsync(pagina, tamaño, categoria);
        return Ok(resultado);
    }

    /// <summary>Obtiene un producto por ID</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var producto = await _service.ObtenerPorIdAsync(id);
        return producto is null ? NotFound() : Ok(producto);
    }

    /// <summary>Crea un nuevo producto</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProductoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Crear([FromBody] ProductoCreateDto dto)
    {
        var producto = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = producto.Id }, producto);
    }

    /// <summary>Actualiza un producto existente</summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProductoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ProductoUpdateDto dto)
    {
        var producto = await _service.ActualizarAsync(id, dto);
        return producto is null ? NotFound() : Ok(producto);
    }

    /// <summary>Elimina (soft delete) un producto</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _service.EliminarAsync(id);
        return eliminado ? NoContent() : NotFound();
    }

    /// <summary>Busca productos por término</summary>
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar([FromQuery] string termino)
    {
        var resultados = await _service.BuscarAsync(termino);
        return Ok(resultados);
    }
}
