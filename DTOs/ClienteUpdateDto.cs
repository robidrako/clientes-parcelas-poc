using System.ComponentModel.DataAnnotations;

namespace ClientesAPI.DTOs;

public class ClienteUpdateDto
{
    [StringLength(100, MinimumLength = 3)]
    public string? Nombre { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [Phone]
    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(200)]
    public string? NombreFinca { get; set; }

    [Range(0.01, 10000)]
    public decimal? Hectareas { get; set; }

    public bool? Activo { get; set; }
}
