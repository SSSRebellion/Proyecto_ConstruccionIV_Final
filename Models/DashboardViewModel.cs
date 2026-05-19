using WebAppTareas.Entidades;

namespace WebAppTareas.Models;

public class DashboardViewModel
{
    public decimal TotalGastosMes { get; set; }
    public decimal TotalGastosAnio { get; set; }
    public decimal PromedioDiario { get; set; }
    public string CategoriaTop { get; set; } = "—";
    public string CategoriaTopIcono { get; set; } = "📦";
    public decimal CategoriaTopMonto { get; set; }

    public int MesActual { get; set; }
    public int AnioActual { get; set; }
    public string NombreMes { get; set; } = string.Empty;

    // Para gráfico de Donut — distribución por categoría
    public List<GastoCategoria> GastosPorCategoria { get; set; } = new();

    // Para gráfico de Barras — últimos 7 días
    public List<GastoDiario> GastosUltimos7Dias { get; set; } = new();

    // Para gráfico de Línea — tendencia mensual últimos 12 meses
    public List<GastoMensual> GastosUltimosMeses { get; set; } = new();

    // Tabla de últimos gastos
    public List<Gasto> UltimosGastos { get; set; } = new();

    public int TotalTransacciones { get; set; }
}

public class GastoCategoria
{
    public string Nombre { get; set; } = string.Empty;
    public string Icono { get; set; } = "📦";
    public string Color { get; set; } = "#6366f1";
    public decimal Total { get; set; }
    public double Porcentaje { get; set; }
}

public class GastoDiario
{
    public string Dia { get; set; } = string.Empty;
    public string FechaCorta { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class GastoMensual
{
    public string Mes { get; set; } = string.Empty;
    public int Anio { get; set; }
    public decimal Total { get; set; }
}
