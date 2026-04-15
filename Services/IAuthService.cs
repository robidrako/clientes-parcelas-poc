using System.Threading.Tasks;
using ClientesAPI.DTOs;
using ClientesAPI.Models;

namespace ClientesAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Login(LoginDto loginDto);
        Task<AuthResponseDto> Register(RegisterDto registerDto);
        Task<UserInfoDto?> GetUserInfo(int userId);
        string GenerateJwtToken(Usuario usuario);
        bool ValidateToken(string token);
    }
}
