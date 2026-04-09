// DTOs/ClienteCreateDto.cs
using System.ComponentModel.DataAnnotations;

namespace ClientesAPI.DTOs;

/// <summary>
/// DTO para creación de clientes
/// </summary>
public class ClienteCreateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio")]
    [EmailAddress(ErrorMessage = "Formato de email inválido")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Formato de teléfono inválido")]
    [StringLength(20, MinimumLength = 7, ErrorMessage = "El teléfono debe tener entre 7 y 20 caracteres")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de la finca es obligatorio")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "El nombre de la finca debe tener entre 3 y 200 caracteres")]
    public string NombreFinca { get; set; } = string.Empty;

    [Required(ErrorMessage = "Las hectáreas son obligatorias")]
    [Range(0.01, 10000, ErrorMessage = "Las hectáreas deben estar entre 0.01 y 10000")]
    public decimal Hectareas { get; set; }
}
