namespace ClientesAPI.Models
{
    public class Parcela
    {
        public int Id { get; set; }  // ← Agrega esta línea (clave primaria)

        public string Nombre { get; set; } = string.Empty;

        public decimal Superficie { get; set; }

        public string? Ubicacion { get; set; }

        public int ClienteId { get; set; }

        public Cliente? Cliente { get; set; }
    }
}
