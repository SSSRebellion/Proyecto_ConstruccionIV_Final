using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebAppTareas.Entidades;

public class Usuario : IdentityUser
{
    [Required]
    [MaxLength(150)]
    public string NombreCompleto { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}
