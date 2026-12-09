namespace SistemaTesis.Models.DTOs
{
    public class ReporteFiltroDto
    {
        public int? IdDocente { get; set; }
        public int? AnioDesde { get; set; }
        public int? AnioHasta { get; set; }
        public int? IdTipoTramite { get; set; }
        public int? IdTipoResolucion { get; set; }
        public int? IdCargo { get; set; }
    }

    public class ReporteFilaDto
    {
        public string Alumnos { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string NumeroResolucion { get; set; } = string.Empty;
        public DateTime? FechaEmision { get; set; }

        // Todos los docentes de la resolución con el cargo que tuvieron en ella
        public List<DocenteCargoDto> Docentes { get; set; } = new();
    }
}
