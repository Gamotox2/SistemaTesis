using System;
using System.Collections.Generic;

namespace SistemaTesis.Models.ViewModels
{
    public class UltimaResolucionDto
    {
        public int IdDocumento { get; set; }
        public string NumeroResolucion { get; set; } = string.Empty;
        public DateTime? FechaEmision { get; set; }
        public int IdTipoTramite { get; set; }
        public string TipoTramite { get; set; } = string.Empty;
        public string? TituloTesis { get; set; }
        public string EstadoSustentacion { get; set; } = "N/D";
    }

    public class DashboardViewModel
    {
        public int TotalResoluciones { get; set; }
        public int TotalTesisSustentadas { get; set; }
        public int TotalTesisPendientes { get; set; }
        public int TotalTesisNoDefinidas { get; set; }
        public int ResolucionesAnioActual { get; set; }
        public int TotalDocentes { get; set; }
        public int AnioActual { get; set; }
        public List<UltimaResolucionDto> UltimasResoluciones { get; set; } = new();
    }
}
