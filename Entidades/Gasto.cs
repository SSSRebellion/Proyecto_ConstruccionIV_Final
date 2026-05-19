using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppTareas.Entidades;

public class Gasto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La descripción del gasto es obligatoria.")]
    [MaxLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 999999999.99, ErrorMessage = "El monto debe ser mayor a 0.")]
    [Display(Name = "Monto ($)")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Debe seleccionar una categoría.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    [ForeignKey(nameof(CategoriaId))]
    public Categoria? Categoria { get; set; }

    [MaxLength(1000, ErrorMessage = "Las notas no pueden superar los 1000 caracteres.")]
    public string? Notas { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    // Relación con el usuario propietario
    public string? UsuarioId { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
}
