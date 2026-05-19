using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppTareas.Data;
using WebAppTareas.Entidades;

namespace WebAppTareas.Controllers;

[Authorize]
public class TareasController : Controller
{
    private readonly ApplicationDbContext _context;

    public TareasController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var tareas = await _context.Tareas
            .Include(t => t.Pasos)
            .Where(t => t.UsuarioId == userId)
            .OrderBy(t => t.Orden)
            .ToListAsync();

        return View(tareas);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Tarea tarea)
    {
        if (!ModelState.IsValid)
        {
            return View(tarea);
        }

        tarea.FechaCreacion = DateTime.Now;
        tarea.UsuarioId = GetUserId();
        _context.Tareas.Add(tarea);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
