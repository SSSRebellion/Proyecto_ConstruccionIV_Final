namespace WebAppTareas.Models;

public class AdminUserViewModel
{
    public string Id { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = "Usuario";
    public DateTime FechaRegistro { get; set; }
    public int TotalGastos { get; set; }
    public int TotalTareas { get; set; }
}

public class AdminDashboardViewModel
{
    public List<AdminUserViewModel> Usuarios { get; set; } = new();
    public int TotalUsuarios { get; set; }
    public int TotalAdmins { get; set; }
    public int RegistrosHoy { get; set; }
    public int TotalGastosSistema { get; set; }
    public int TotalTareasSistema { get; set; }
}
