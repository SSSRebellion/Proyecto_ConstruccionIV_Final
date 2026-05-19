using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebAppTareas.Entidades;

namespace WebAppTareas.Data;

public class ApplicationDbContext : IdentityDbContext<Usuario>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tarea> Tareas { get; set; }
    public DbSet<Paso> Pasos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Gasto> Gastos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar precisión decimal para Monto
        modelBuilder.Entity<Gasto>()
            .Property(g => g.Monto)
            .HasColumnType("decimal(18,2)");

        // Relación Gasto -> Categoria
        modelBuilder.Entity<Gasto>()
            .HasOne(g => g.Categoria)
            .WithMany(c => c.Gastos)
            .HasForeignKey(g => g.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación Gasto -> Usuario
        modelBuilder.Entity<Gasto>()
            .HasOne(g => g.Usuario)
            .WithMany()
            .HasForeignKey(g => g.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación Tarea -> Usuario
        modelBuilder.Entity<Tarea>()
            .HasOne(t => t.Usuario)
            .WithMany()
            .HasForeignKey(t => t.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed de categorías predefinidas
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Alimentación", Icono = "🍔", Color = "#f97316" },
            new Categoria { Id = 2, Nombre = "Transporte", Icono = "🚗", Color = "#3b82f6" },
            new Categoria { Id = 3, Nombre = "Vivienda", Icono = "🏠", Color = "#8b5cf6" },
            new Categoria { Id = 4, Nombre = "Servicios", Icono = "💡", Color = "#eab308" },
            new Categoria { Id = 5, Nombre = "Entretenimiento", Icono = "🎮", Color = "#ec4899" },
            new Categoria { Id = 6, Nombre = "Salud", Icono = "🏥", Color = "#10b981" },
            new Categoria { Id = 7, Nombre = "Educación", Icono = "📚", Color = "#06b6d4" },
            new Categoria { Id = 8, Nombre = "Ropa", Icono = "👕", Color = "#f43f5e" },
            new Categoria { Id = 9, Nombre = "Tecnología", Icono = "💻", Color = "#6366f1" },
            new Categoria { Id = 10, Nombre = "Otros", Icono = "📦", Color = "#64748b" }
        );
    }
}
