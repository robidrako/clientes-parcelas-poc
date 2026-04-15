// Controllers/ClientesController.cs
using ClientesAPI.DTOs;
using ClientesAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientesAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]   // ← Proteger todo el controlador
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;
    private readonly ILogger<ClientesController> _logger;

    public ClientesController(IClienteService clienteService, ILogger<ClientesController> logger)
    {
        _clienteService = clienteService;
        _logger = logger;
    }
    /// <summary>
    /// Obtiene todos los clientes con paginación
    /// </summary>
    /// <param name="pageNumber">Número de página (default: 1)</param>
    /// <param name="pageSize">Tamaño de página (default: 10, max: 50)</param>
    /// <param name="searchTerm">Término de búsqueda (opcional)</param>
    /// <param name="sortBy">Campo para ordenar (default: FechaRegistro)</param>
    /// <param name="sortDescending">Orden descendente (default: true)</param>
    /// <returns>Lista paginada de clientes</returns>
    [HttpGet("paged")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<ClienteResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<ClienteResponseDto>>> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? sortBy = "FechaRegistro",
        [FromQuery] bool sortDescending = true)
    {
        var paginationParams = new PaginationParams
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            SearchTerm = searchTerm,
            SortBy = sortBy,
            SortDescending = sortDescending
        };

        var result = await _clienteService.GetPagedAsync(paginationParams);
        return Ok(result);
    }

    // Mantener el endpoint original para compatibilidad
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ClienteResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClienteResponseDto>>> GetAll()
    {
        var clientes = await _clienteService.GetAllAsync();
        return Ok(clientes);
    }
    

    /// <summary>
    /// Obtiene un cliente específico por ID
    /// </summary>
    /// <param name="id">ID del cliente</param>
    /// <returns>Cliente solicitado</returns>
    /// <response code="200">Retorna el cliente encontrado</response>
    /// <response code="404">Cliente no encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponseDto>> GetById(int id)
    {
        var cliente = await _clienteService.GetByIdAsync(id);

        if (cliente == null)
        {
            return NotFound(new { message = $"Cliente con ID {id} no encontrado" });
        }

        return Ok(cliente);
    }

    /// <summary>
    /// Crea un nuevo cliente
    /// </summary>
    /// <param name="createDto">Datos del cliente a crear</param>
    /// <returns>Cliente creado</returns>
    /// <response code="201">Cliente creado exitosamente</response>
    /// <response code="400">Datos inválidos o email duplicado</response>
    [HttpPost]
    [Authorize(Roles = "Admin")]  // ← Solo Admin puede crear
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteResponseDto>> Create([FromBody] ClienteCreateDto createDto)
    {
        try
        {
            var cliente = await _clienteService.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Actualiza un cliente existente
    /// </summary>
    /// <param name="id">ID del cliente</param>
    /// <param name="updateDto">Datos a actualizar</param>
    /// <returns>Cliente actualizado</returns>
    /// <response code="200">Cliente actualizado exitosamente</response>
    /// <response code="404">Cliente no encontrado</response>
    /// <response code="400">Datos inválidos</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteResponseDto>> Update(int id, [FromBody] ClienteUpdateDto updateDto)
    {
        try
        {
            var cliente = await _clienteService.UpdateAsync(id, updateDto);

            if (cliente == null)
            {
                return NotFound(new { message = $"Cliente con ID {id} no encontrado" });
            }

            return Ok(cliente);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Elimina un cliente (soft delete)
    /// </summary>
    /// <param name="id">ID del cliente</param>
    /// <returns>Sin contenido</returns>
    /// <response code="204">Cliente eliminado exitosamente</response>
    /// <response code="404">Cliente no encontrado</response>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]  // ← Solo Admin puede eliminar
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _clienteService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new { message = $"Cliente con ID {id} no encontrado" });
        }

        return NoContent();
    }
}