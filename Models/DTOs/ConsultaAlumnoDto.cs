namespace SistemaTesis.Models.DTOs
{
    public class ConsultaAlumnoFiltroDto
    {
        public int? IdEstudiante { get; set; }

        // Opcional: si viene vacío se muestran TODOS los docentes de cada resolución.
        public int? IdDocente { get; set; }

        // Opcional y solo aplica junto con IdDocente (1=Asesor, 2=Presidente, 3=Secretario, 4=Vocal)
        public int? IdCargo { get; set; }
    }

    public class DocenteCargoDto
    {
        public int IdDocente { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int IdCargo { get; set; }
        public string Cargo { get; set; } = string.Empty;
    }

    public class ResolucionAlumnoDto
    {
        public int IdResolucion { get; set; }
        public string NumeroResolucion { get; set; } = string.Empty;
        public DateTime? FechaEmision { get; set; }
        public string TipoTramite { get; set; } = string.Empty;
        public string TipoResolucion { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;
        public string? Modalidad { get; set; }
        public string? Sede { get; set; }
        public int? AnioSustentacion { get; set; }
        public string EstadoSustentacion { get; set; } = "N/D";
        public DateTime? FechaSustentacion { get; set; }

        // Otros alumnos de la misma tesis (tesis en pareja/grupo)
        public List<string> Companeros { get; set; } = new();

        public List<DocenteCargoDto> Docentes { get; set; } = new();
    }

    public class ConsultaAlumnoResultadoDto
    {
        public int IdEstudiante { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;

        // Total de resoluciones del alumno ANTES de aplicar el filtro de docente
        public int TotalResolucionesAlumno { get; set; }

        public List<ResolucionAlumnoDto> Resoluciones { get; set; } = new();
    }
}
