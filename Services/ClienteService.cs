//Services / ClienteService.cs;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using ClientesAPI.Data;
using ClientesAPI.Models;
using ClientesAPI.DTOs;

namespace ClientesAPI.Services;

public class ClienteService : IClienteService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ClienteService> _logger;

    public ClienteService(ApplicationDbContext context, ILogger<ClienteService> logger)
    {
        _context = context;
        _logger = logger;
    }
    public async Task<PagedResponse<ClienteResponseDto>> GetPagedAsync(PaginationParams paginationParams)
    {
        var query = _context.Clientes
            .Where(c => c.Activo)
            .AsQueryable();

        // Aplicar búsqueda
        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            var searchTerm = paginationParams.SearchTerm.ToLower();
            query = query.Where(c =>
                c.Nombre.ToLower().Contains(searchTerm) ||
                c.Email.ToLower().Contains(searchTerm) ||
                c.NombreFinca.ToLower().Contains(searchTerm) ||
                c.Telefono.Contains(searchTerm)
            );
        }

        // Obtener total de registros (para paginación)
        var totalRecords = await query.CountAsync();

        // Aplicar ordenamiento dinámico
        if (!string.IsNullOrWhiteSpace(paginationParams.SortBy))
        {
            var sortDirection = paginationParams.SortDescending ? "descending" : "ascending";
            query = query.OrderBy($"{paginationParams.SortBy} {sortDirection}");
        }
        else
        {
            query = query.OrderByDescending(c => c.FechaRegistro);
        }

        // Aplicar paginación
        var items = await query
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .Select(c => MapToResponseDto(c))
            .ToListAsync();

        return new PagedResponse<ClienteResponseDto>(items, totalRecords, paginationParams.PageNumber, paginationParams.PageSize);
    }
    public async Task<IEnumerable<ClienteResponseDto>> GetAllAsync()
    {
        var clientes = await _context.Clientes
            .Where(c => c.Activo)
            .OrderByDescending(c => c.FechaRegistro)
            .ToListAsync();

        return clientes.Select(MapToResponseDto);
    }

    public async Task<ClienteResponseDto?> GetByIdAsync(int id)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.Id == id && c.Activo);

        return cliente != null ? MapToResponseDto(cliente) : null;
    }

    public async Task<ClienteResponseDto> CreateAsync(ClienteCreateDto createDto)
    {
        // Validar email único
        var emailExists = await _context.Clientes
            .AnyAsync(c => c.Email == createDto.Email);

        if (emailExists)
        {
            throw new InvalidOperationException("Ya existe un cliente con este email");
        }

        var cliente = new Cliente
        {
            Nombre = createDto.Nombre,
            Email = createDto.Email,
            Telefono = createDto.Telefono,
            NombreFinca = createDto.NombreFinca,
            Hectareas = createDto.Hectareas,
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Cliente creado: {Nombre} - ID: {Id}", cliente.Nombre, cliente.Id);

        return MapToResponseDto(cliente);
    }

    public async Task<ClienteResponseDto?> UpdateAsync(int id, ClienteUpdateDto updateDto)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null || !cliente.Activo)
        {
            return null;
        }

        // Actualizar solo campos proporcionados
        if (!string.IsNullOrWhiteSpace(updateDto.Nombre))
            cliente.Nombre = updateDto.Nombre;

        if (!string.IsNullOrWhiteSpace(updateDto.Email))
        {
            // Validar email único si cambia
            var emailExists = await _context.Clientes
                .AnyAsync(c => c.Email == updateDto.Email && c.Id != id);

            if (emailExists)
                throw new InvalidOperationException("Ya existe otro cliente con este email");

            cliente.Email = updateDto.Email;
        }

        if (!string.IsNullOrWhiteSpace(updateDto.Telefono))
            cliente.Telefono = updateDto.Telefono;

        if (!string.IsNullOrWhiteSpace(updateDto.NombreFinca))
            cliente.NombreFinca = updateDto.NombreFinca;

        if (updateDto.Hectareas.HasValue)
            cliente.Hectareas = updateDto.Hectareas.Value;

        if (updateDto.Activo.HasValue)
            cliente.Activo = updateDto.Activo.Value;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Cliente actualizado: ID {Id}", id);

        return MapToResponseDto(cliente);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null || !cliente.Activo)
        {
            return false;
        }

        // Soft delete
        cliente.Activo = false;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Cliente eliminado (soft delete): ID {Id}", id);

        return true;
    }

    private static ClienteResponseDto MapToResponseDto(Cliente cliente)
    {
        return new ClienteResponseDto
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Email = cliente.Email,
            Telefono = cliente.Telefono,
            NombreFinca = cliente.NombreFinca,
            Hectareas = cliente.Hectareas,
            FechaRegistro = cliente.FechaRegistro,
            Activo = cliente.Activo
        };
    }
}