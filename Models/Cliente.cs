// Models/Cliente.cs
namespace ClientesAPI.Models;

/// <summary>
/// Entidad principal para el registro de clientes y sus parcelas
/// </summary>
public class Cliente
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string NombreFinca { get; set; } = string.Empty;

    public decimal Hectareas { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; } = true;

    // Relación: Un cliente puede tener múltiples parcelas
    public ICollection<Parcela>? Parcelas { get; set; }
}