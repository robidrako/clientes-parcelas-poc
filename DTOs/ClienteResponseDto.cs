// DTOs/ClienteResponseDto.cs
namespace ClientesAPI.DTOs;

public class ClienteResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string NombreFinca { get; set; } = string.Empty;
    public decimal Hectareas { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; }
}
