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
    public DbSet<Usuario> Usuarios { get; set; }  // ← Agregar esta línea

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Role).HasMaxLength(20);
        });

        // Configuraciones existentes de Cliente y Parcela...

        // Crear usuario admin por defecto
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!");

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario
            {
                Id = 1,
                Username = "admin",
                Email = "admin@clientesapi.com",
                PasswordHash = passwordHash,
                Role = "Admin",
                CreatedAt = DateTime.UtcNow,
                Activo = true
            }
        );
    }
}