using ClientesAPI.DTOs;

namespace ClientesAPI.Services;

public interface IClienteService
{
    Task<IEnumerable<ClienteResponseDto>> GetAllAsync();
    Task<PagedResponse<ClienteResponseDto>> GetPagedAsync(PaginationParams paginationParams);
    Task<ClienteResponseDto?> GetByIdAsync(int id);
    Task<ClienteResponseDto> CreateAsync(ClienteCreateDto createDto);
    Task<ClienteResponseDto?> UpdateAsync(int id, ClienteUpdateDto updateDto);
    Task<bool> DeleteAsync(int id);
}
