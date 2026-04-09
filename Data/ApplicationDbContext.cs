using Microsoft.EntityFrameworkCore;
using ClientesAPI.Models;

namespace ClientesAPI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Parcela> Parcelas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuraciones de validación a nivel de BD
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Telefono).HasMaxLength(20);
            entity.Property(e => e.NombreFinca).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Hectareas).HasPrecision(18, 2);
        });

        // Datos semilla para pruebas
        modelBuilder.Entity<Cliente>().HasData(
            new Cliente
            {
                Id = 1,
                Nombre = "Juan Pérez",
                Email = "juan.perez@ejemplo.com",
                Telefono = "3001234567",
                NombreFinca = "La Esperanza",
                Hectareas = 50.5m,
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            }
        );
    }
}