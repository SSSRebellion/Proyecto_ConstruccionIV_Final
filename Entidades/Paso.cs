using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppTareas.Entidades;

public class Paso
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public int TareaId { get; set; }

    [Required(ErrorMessage = "La descripcion del paso es obligatoria.")]
    [MaxLength(500, ErrorMessage = "La descripcion no puede superar los 500 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    public bool Realizado { get; set; } = false;

    [Required]
    public int Orden { get; set; }

    [ForeignKey(nameof(TareaId))]
    public Tarea? Tarea { get; set; }
}
