using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppTareas.Data;
using WebAppTareas.Entidades;
using WebAppTareas.Models;

namespace WebAppTareas.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<Usuario> _userManager;
    private readonly ApplicationDbContext _context;

    public AdminController(UserManager<Usuario> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    // GET: /Admin
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();
        var userViewModels = new List<AdminUserViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userViewModels.Add(new AdminUserViewModel
            {
                Id = user.Id,
                NombreCompleto = user.NombreCompleto,
                Email = user.Email ?? "",
                Rol = roles.Contains("Admin") ? "Admin" : "Usuario",
                FechaRegistro = user.FechaRegistro,
                TotalGastos = await _context.Gastos.CountAsync(g => g.UsuarioId == user.Id),
                TotalTareas = await _context.Tareas.CountAsync(t => t.UsuarioId == user.Id)
            });
        }

        var viewModel = new AdminDashboardViewModel
        {
            Usuarios = userViewModels.OrderByDescending(u => u.FechaRegistro).ToList(),
            TotalUsuarios = users.Count,
            TotalAdmins = userViewModels.Count(u => u.Rol == "Admin"),
            RegistrosHoy = userViewModels.Count(u => u.FechaRegistro.Date == DateTime.Today),
            TotalGastosSistema = await _context.Gastos.CountAsync(),
            TotalTareasSistema = await _context.Tareas.CountAsync()
        };

        ViewData["Title"] = "Panel de Administración";
        return View(viewModel);
    }

    // POST: /Admin/ToggleRole
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRole(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        // No permitir cambiar el rol del usuario actual
        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["ErrorMessage"] = "No puedes cambiar tu propio rol.";
            return RedirectToAction(nameof(Index));
        }

        var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

        if (isAdmin)
        {
            await _userManager.RemoveFromRoleAsync(user, "Admin");
            await _userManager.AddToRoleAsync(user, "Usuario");
            TempData["SuccessMessage"] = $"{user.NombreCompleto} ahora es Usuario.";
        }
        else
        {
            await _userManager.RemoveFromRoleAsync(user, "Usuario");
            await _userManager.AddToRoleAsync(user, "Admin");
            TempData["SuccessMessage"] = $"{user.NombreCompleto} ahora es Administrador.";
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/DeleteUser
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        // No permitir eliminar el usuario actual
        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["ErrorMessage"] = "No puedes eliminarte a ti mismo.";
            return RedirectToAction(nameof(Index));
        }

        // Eliminar gastos y tareas del usuario
        var gastos = await _context.Gastos.Where(g => g.UsuarioId == user.Id).ToListAsync();
        _context.Gastos.RemoveRange(gastos);

        var tareas = await _context.Tareas.Where(t => t.UsuarioId == user.Id).ToListAsync();
        _context.Tareas.RemoveRange(tareas);

        await _context.SaveChangesAsync();

        var result = await _userManager.DeleteAsync(user);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = $"Usuario {user.NombreCompleto} eliminado exitosamente.";
        }
        else
        {
            TempData["ErrorMessage"] = "Error al eliminar el usuario.";
        }

        return RedirectToAction(nameof(Index));
    }
}
