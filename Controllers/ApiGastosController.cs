using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppTareas.Data;

namespace WebAppTareas.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ApiGastosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ApiGastosController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET: api/apigastos/resumen?anio=2026&mes=5
    [HttpGet("resumen")]
    public async Task<IActionResult> GetResumen(int? anio, int? mes)
    {
        var userId = GetUserId();
        var ahora = DateTime.Now;
        anio ??= ahora.Year;
        mes ??= ahora.Month;

        var totalMes = await _context.Gastos
            .Where(g => g.UsuarioId == userId && g.Fecha.Year == anio && g.Fecha.Month == mes)
            .SumAsync(g => (decimal?)g.Monto) ?? 0;

        var totalAnio = await _context.Gastos
            .Where(g => g.UsuarioId == userId && g.Fecha.Year == anio)
            .SumAsync(g => (decimal?)g.Monto) ?? 0;

        var diasEnMes = DateTime.DaysInMonth(anio.Value, mes.Value);
        var promedioDiario = diasEnMes > 0 ? totalMes / diasEnMes : 0;

        var transacciones = await _context.Gastos
            .Where(g => g.UsuarioId == userId && g.Fecha.Year == anio && g.Fecha.Month == mes)
            .CountAsync();

        return Ok(new
        {
            totalMes,
            totalAnio,
            promedioDiario,
            transacciones
        });
    }

    // GET: api/apigastos/por-categoria?anio=2026&mes=5
    [HttpGet("por-categoria")]
    public async Task<IActionResult> GetPorCategoria(int? anio, int? mes)
    {
        var userId = GetUserId();
        var ahora = DateTime.Now;
        anio ??= ahora.Year;
        mes ??= ahora.Month;

        var datos = await _context.Gastos
            .Include(g => g.Categoria)
            .Where(g => g.UsuarioId == userId && g.Fecha.Year == anio && g.Fecha.Month == mes)
            .GroupBy(g => new { g.Categoria!.Nombre, g.Categoria.Color, g.Categoria.Icono })
            .Select(g => new
            {
                nombre = g.Key.Nombre,
                color = g.Key.Color,
                icono = g.Key.Icono,
                total = g.Sum(x => x.Monto)
            })
            .OrderByDescending(g => g.total)
            .ToListAsync();

        return Ok(datos);
    }

    // GET: api/apigastos/por-mes?anio=2026
    [HttpGet("por-mes")]
    public async Task<IActionResult> GetPorMes(int? anio)
    {
        var userId = GetUserId();
        anio ??= DateTime.Now.Year;

        var meses = new[] { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };

        var datos = await _context.Gastos
            .Where(g => g.UsuarioId == userId && g.Fecha.Year == anio)
            .GroupBy(g => g.Fecha.Month)
            .Select(g => new
            {
                mes = g.Key,
                total = g.Sum(x => x.Monto)
            })
            .ToListAsync();

        var resultado = Enumerable.Range(1, 12).Select(m => new
        {
            mes = meses[m - 1],
            total = datos.FirstOrDefault(d => d.mes == m)?.total ?? 0
        });

        return Ok(resultado);
    }

    // GET: api/apigastos/ultimos-7-dias
    [HttpGet("ultimos-7-dias")]
    public async Task<IActionResult> GetUltimos7Dias()
    {
        var userId = GetUserId();
        var dias = new[] { "Dom", "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb" };
        var hoy = DateTime.Today;
        var hace7 = hoy.AddDays(-6);

        var datos = await _context.Gastos
            .Where(g => g.UsuarioId == userId && g.Fecha >= hace7 && g.Fecha <= hoy)
            .GroupBy(g => g.Fecha.Date)
            .Select(g => new
            {
                fecha = g.Key,
                total = g.Sum(x => x.Monto)
            })
            .ToListAsync();

        var resultado = Enumerable.Range(0, 7).Select(i =>
        {
            var fecha = hace7.AddDays(i);
            return new
            {
                dia = dias[(int)fecha.DayOfWeek],
                fechaCorta = fecha.ToString("dd/MM"),
                total = datos.FirstOrDefault(d => d.fecha == fecha)?.total ?? 0
            };
        });

        return Ok(resultado);
    }

    // DELETE: api/apigastos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var gasto = await _context.Gastos.FirstOrDefaultAsync(g => g.Id == id && g.UsuarioId == userId);
        if (gasto == null) return NotFound();

        _context.Gastos.Remove(gasto);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Gasto eliminado exitosamente." });
    }
}
