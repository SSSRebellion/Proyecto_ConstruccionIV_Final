using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppTareas.Data;
using WebAppTareas.Entidades;
using WebAppTareas.Models;

namespace WebAppTareas.Controllers;

[Authorize]
public class GastosController : Controller
{
    private readonly ApplicationDbContext _context;

    public GastosController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET: Gastos — Lista con filtros y paginación
    public async Task<IActionResult> Index(
        string? buscarTexto,
        int? categoriaId,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? ordenarPor,
        int pagina = 1)
    {
        var userId = GetUserId();
        var query = _context.Gastos
            .Include(g => g.Categoria)
            .Where(g => g.UsuarioId == userId)
            .AsQueryable();

        // Filtro por texto (descripción o notas)
        if (!string.IsNullOrWhiteSpace(buscarTexto))
        {
            var texto = buscarTexto.Trim().ToLower();
            query = query.Where(g =>
                g.Descripcion.ToLower().Contains(texto) ||
                (g.Notas != null && g.Notas.ToLower().Contains(texto)));
        }

        // Filtro por categoría
        if (categoriaId.HasValue && categoriaId > 0)
        {
            query = query.Where(g => g.CategoriaId == categoriaId.Value);
        }

        // Filtro por rango de fechas
        if (fechaDesde.HasValue)
        {
            query = query.Where(g => g.Fecha >= fechaDesde.Value);
        }
        if (fechaHasta.HasValue)
        {
            query = query.Where(g => g.Fecha <= fechaHasta.Value);
        }

        // Obtener total filtrado
        var totalFiltrado = await query.SumAsync(g => (decimal?)g.Monto) ?? 0;

        // Ordenamiento
        query = ordenarPor switch
        {
            "fecha_asc" => query.OrderBy(g => g.Fecha),
            "monto_desc" => query.OrderByDescending(g => g.Monto),
            "monto_asc" => query.OrderBy(g => g.Monto),
            "categoria" => query.OrderBy(g => g.Categoria!.Nombre),
            _ => query.OrderByDescending(g => g.Fecha)
        };

        // Paginación
        const int registrosPorPagina = 15;
        var totalRegistros = await query.CountAsync();
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)registrosPorPagina);

        if (pagina < 1) pagina = 1;
        if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

        var gastos = await query
            .Skip((pagina - 1) * registrosPorPagina)
            .Take(registrosPorPagina)
            .ToListAsync();

        var viewModel = new GastoFilterViewModel
        {
            BuscarTexto = buscarTexto,
            CategoriaId = categoriaId,
            FechaDesde = fechaDesde,
            FechaHasta = fechaHasta,
            OrdenarPor = ordenarPor,
            Gastos = gastos,
            Categorias = await _context.Categorias.OrderBy(c => c.Nombre).ToListAsync(),
            TotalFiltrado = totalFiltrado,
            Pagina = pagina,
            TotalPaginas = totalPaginas,
            TotalRegistros = totalRegistros,
            RegistrosPorPagina = registrosPorPagina
        };

        return View(viewModel);
    }

    // GET: Gastos/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var userId = GetUserId();
        var gasto = await _context.Gastos
            .Include(g => g.Categoria)
            .FirstOrDefaultAsync(g => g.Id == id && g.UsuarioId == userId);

        if (gasto == null) return NotFound();

        return View(gasto);
    }

    // GET: Gastos/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Categorias = new SelectList(
            await _context.Categorias.OrderBy(c => c.Nombre).ToListAsync(),
            "Id", "Nombre");
        return View();
    }

    // POST: Gastos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Gasto gasto)
    {
        if (ModelState.IsValid)
        {
            gasto.FechaCreacion = DateTime.Now;
            gasto.UsuarioId = GetUserId();
            _context.Gastos.Add(gasto);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Gasto registrado exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Categorias = new SelectList(
            await _context.Categorias.OrderBy(c => c.Nombre).ToListAsync(),
            "Id", "Nombre", gasto.CategoriaId);
        return View(gasto);
    }

    // GET: Gastos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var userId = GetUserId();
        var gasto = await _context.Gastos.FirstOrDefaultAsync(g => g.Id == id && g.UsuarioId == userId);
        if (gasto == null) return NotFound();

        ViewBag.Categorias = new SelectList(
            await _context.Categorias.OrderBy(c => c.Nombre).ToListAsync(),
            "Id", "Nombre", gasto.CategoriaId);
        return View(gasto);
    }

    // POST: Gastos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Gasto gasto)
    {
        if (id != gasto.Id) return NotFound();

        var userId = GetUserId();

        if (ModelState.IsValid)
        {
            try
            {
                var gastoExistente = await _context.Gastos.FirstOrDefaultAsync(g => g.Id == id && g.UsuarioId == userId);
                if (gastoExistente == null) return NotFound();

                gastoExistente.Descripcion = gasto.Descripcion;
                gastoExistente.Monto = gasto.Monto;
                gastoExistente.Fecha = gasto.Fecha;
                gastoExistente.CategoriaId = gasto.CategoriaId;
                gastoExistente.Notas = gasto.Notas;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Gasto actualizado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Gastos.AnyAsync(g => g.Id == id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Categorias = new SelectList(
            await _context.Categorias.OrderBy(c => c.Nombre).ToListAsync(),
            "Id", "Nombre", gasto.CategoriaId);
        return View(gasto);
    }

    // POST: Gastos/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var gasto = await _context.Gastos.FirstOrDefaultAsync(g => g.Id == id && g.UsuarioId == userId);
        if (gasto == null) return NotFound();

        _context.Gastos.Remove(gasto);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Gasto eliminado exitosamente.";

        return RedirectToAction(nameof(Index));
    }
}
