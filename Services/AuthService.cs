using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ClientesAPI.Data;
using ClientesAPI.Models;
using ClientesAPI.DTOs;

namespace ClientesAPI.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(ApplicationDbContext context, IConfiguration configuration, ILogger<AuthService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<AuthResponseDto> Login(LoginDto loginDto)
    {
        // Buscar usuario por username o email
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Username == loginDto.Username || u.Email == loginDto.Username);

        if (usuario == null)
            throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");

        if (!usuario.Activo)
            throw new UnauthorizedAccessException("Usuario desactivado");

        // Verificar contraseña
        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, usuario.PasswordHash))
            throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");

        // Generar token
        var token = GenerateJwtToken(usuario);

        _logger.LogInformation("Usuario {Username} ha iniciado sesión", usuario.Username);

        return new AuthResponseDto
        {
            Token = token,
            Username = usuario.Username,
            Email = usuario.Email,
            Role = usuario.Role,
            ExpiresAt = DateTime.UtcNow.AddHours(8)
        };
    }

    public async Task<AuthResponseDto> Register(RegisterDto registerDto)
    {
        // Verificar si el usuario ya existe
        var existingUser = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Username == registerDto.Username || u.Email == registerDto.Email);

        if (existingUser != null)
        {
            if (existingUser.Username == registerDto.Username)
                throw new InvalidOperationException("El nombre de usuario ya está en uso");
            else
                throw new InvalidOperationException("El email ya está registrado");
        }

        // Crear nuevo usuario
        var usuario = new Usuario
        {
            Username = registerDto.Username,
            Email = registerDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            Role = "User",
            CreatedAt = DateTime.UtcNow,
            Activo = true
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        // Generar token
        var token = GenerateJwtToken(usuario);

        _logger.LogInformation("Nuevo usuario registrado: {Username}", usuario.Username);

        return new AuthResponseDto
        {
            Token = token,
            Username = usuario.Username,
            Email = usuario.Email,
            Role = usuario.Role,
            ExpiresAt = DateTime.UtcNow.AddHours(8)
        };
    }

    public async Task<UserInfoDto?> GetUserInfo(int userId)
    {
        var usuario = await _context.Usuarios.FindAsync(userId);

        if (usuario == null)
            return null;

        return new UserInfoDto
        {
            Id = usuario.Id,
            Username = usuario.Username,
            Email = usuario.Email,
            Role = usuario.Role
        };
    }
    public string GenerateJwtToken(Usuario usuario)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyForJWTTokenGeneration2024!";
        var key = Encoding.UTF8.GetBytes(secretKey);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Username),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Role)
        };

        var credentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(8);

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"] ?? "ClientesAPI",
            audience: jwtSettings["Audience"] ?? "ClientesAPIClient",
            claims: claims,
            expires: expires,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


    public bool ValidateToken(string token)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyForJWTTokenGeneration2024!";

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(secretKey);

        try
        {
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out _);

            return true;
        }
        catch
        {
            return false;
        }
    }
}