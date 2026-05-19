using WebAppTareas.Entidades;

namespace WebAppTareas.Models;

public class GastoFilterViewModel
{
    // Filtros
    public string? BuscarTexto { get; set; }
    public int? CategoriaId { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public string? OrdenarPor { get; set; }

    // Datos
    public List<Gasto> Gastos { get; set; } = new();
    public List<Categoria> Categorias { get; set; } = new();
    public decimal TotalFiltrado { get; set; }

    // Paginación
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; }
    public int TotalRegistros { get; set; }
    public int RegistrosPorPagina { get; set; } = 15;

    public bool TienePaginaAnterior => Pagina > 1;
    public bool TienePaginaSiguiente => Pagina < TotalPaginas;
}
