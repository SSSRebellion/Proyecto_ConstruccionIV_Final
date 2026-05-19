using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppTareas.Entidades;

public class Tarea
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El titulo de la tarea es obligatorio.")]
    [MaxLength(250, ErrorMessage = "El titulo no puede superar los 250 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "La descripcion no puede superar los 500 caracteres.")]
    public string? Descripcion { get; set; }

    [Required]
    public int Orden { get; set; }

    [Required]
    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public List<Paso> Pasos { get; set; } = new();

    // Relación con el usuario propietario
    public string? UsuarioId { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
}
