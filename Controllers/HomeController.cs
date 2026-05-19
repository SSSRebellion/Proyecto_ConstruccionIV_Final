using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppTareas.Data;
using WebAppTareas.Models;

namespace WebAppTareas.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index(int? mes, int? anio)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var ahora = DateTime.Now;
            mes ??= ahora.Month;
            anio ??= ahora.Year;

            var mesesNombres = new CultureInfo("es-ES").DateTimeFormat.MonthNames;

            // Total del mes
            var totalMes = await _context.Gastos
                .Where(g => g.UsuarioId == userId && g.Fecha.Year == anio && g.Fecha.Month == mes)
                .SumAsync(g => (decimal?)g.Monto) ?? 0;

            // Total del año
            var totalAnio = await _context.Gastos
                .Where(g => g.UsuarioId == userId && g.Fecha.Year == anio)
                .SumAsync(g => (decimal?)g.Monto) ?? 0;

            // Promedio diario del mes
            var diasEnMes = DateTime.DaysInMonth(anio.Value, mes.Value);
            var promedioDiario = diasEnMes > 0 ? totalMes / diasEnMes : 0;

            // Transacciones del mes
            var totalTransacciones = await _context.Gastos
                .Where(g => g.UsuarioId == userId && g.Fecha.Year == anio && g.Fecha.Month == mes)
                .CountAsync();

            // Gastos por categoría (para donut)
            var gastosPorCategoria = await _context.Gastos
                .Include(g => g.Categoria)
                .Where(g => g.UsuarioId == userId && g.Fecha.Year == anio && g.Fecha.Month == mes)
                .GroupBy(g => new { g.Categoria!.Nombre, g.Categoria.Icono, g.Categoria.Color })
                .Select(g => new GastoCategoria
                {
                    Nombre = g.Key.Nombre,
                    Icono = g.Key.Icono,
                    Color = g.Key.Color,
                    Total = g.Sum(x => x.Monto)
                })
                .OrderByDescending(g => g.Total)
                .ToListAsync();

            // Calcular porcentajes
            if (totalMes > 0)
            {
                foreach (var gc in gastosPorCategoria)
                {
                    gc.Porcentaje = Math.Round((double)(gc.Total / totalMes) * 100, 1);
                }
            }

            // Categoría top
            var categoriaTop = gastosPorCategoria.FirstOrDefault();

            // Últimos 7 días (para barras)
            var diasSemana = new[] { "Dom", "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb" };
            var hoy = DateTime.Today;
            var hace7 = hoy.AddDays(-6);

            var datosUltimos7 = await _context.Gastos
                .Where(g => g.UsuarioId == userId && g.Fecha >= hace7 && g.Fecha <= hoy)
                .GroupBy(g => g.Fecha.Date)
                .Select(g => new { Fecha = g.Key, Total = g.Sum(x => x.Monto) })
                .ToListAsync();

            var gastosUltimos7Dias = Enumerable.Range(0, 7).Select(i =>
            {
                var fecha = hace7.AddDays(i);
                return new GastoDiario
                {
                    Dia = diasSemana[(int)fecha.DayOfWeek],
                    FechaCorta = fecha.ToString("dd/MM"),
                    Total = datosUltimos7.FirstOrDefault(d => d.Fecha == fecha)?.Total ?? 0
                };
            }).ToList();

            // Tendencia mensual últimos 12 meses (para línea)
            var mesesAbrev = new[] { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
            var hace12Meses = new DateTime(ahora.Year, ahora.Month, 1).AddMonths(-11);

            var datosMensuales = await _context.Gastos
                .Where(g => g.UsuarioId == userId && g.Fecha >= hace12Meses)
                .GroupBy(g => new { g.Fecha.Year, g.Fecha.Month })
                .Select(g => new { Anio = g.Key.Year, Mes = g.Key.Month, Total = g.Sum(x => x.Monto) })
                .ToListAsync();

            var gastosUltimosMeses = Enumerable.Range(0, 12).Select(i =>
            {
                var fecha = hace12Meses.AddMonths(i);
                return new GastoMensual
                {
                    Mes = mesesAbrev[fecha.Month - 1],
                    Anio = fecha.Year,
                    Total = datosMensuales.FirstOrDefault(d => d.Anio == fecha.Year && d.Mes == fecha.Month)?.Total ?? 0
                };
            }).ToList();

            // Últimos 10 gastos
            var ultimosGastos = await _context.Gastos
                .Include(g => g.Categoria)
                .Where(g => g.UsuarioId == userId)
                .OrderByDescending(g => g.Fecha)
                .ThenByDescending(g => g.FechaCreacion)
                .Take(10)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalGastosMes = totalMes,
                TotalGastosAnio = totalAnio,
                PromedioDiario = promedioDiario,
                CategoriaTop = categoriaTop?.Nombre ?? "—",
                CategoriaTopIcono = categoriaTop?.Icono ?? "📦",
                CategoriaTopMonto = categoriaTop?.Total ?? 0,
                MesActual = mes.Value,
                AnioActual = anio.Value,
                NombreMes = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(mesesNombres[mes.Value - 1]),
                GastosPorCategoria = gastosPorCategoria,
                GastosUltimos7Dias = gastosUltimos7Dias,
                GastosUltimosMeses = gastosUltimosMeses,
                UltimosGastos = ultimosGastos,
                TotalTransacciones = totalTransacciones
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
