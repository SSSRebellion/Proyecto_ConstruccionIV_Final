using System.ComponentModel.DataAnnotations;

namespace WebAppTareas.Entidades;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(10)]
    public string Icono { get; set; } = "📦";

    [MaxLength(20)]
    public string Color { get; set; } = "#6366f1";

    public List<Gasto> Gastos { get; set; } = new();
}
