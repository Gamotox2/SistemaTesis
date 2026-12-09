using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaTesis.Models.DTOs
{
    public class EstudianteInputDto
    {
        public int? IdEstudiante { get; set; } // Nulo si es nuevo en la BD

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        public string Apellidos { get; set; } = string.Empty;
    }

    public class RegistroDocumentoDto
    {
        // Identificador primario usado para el MODO EDICIÓN (int? permite null en modo nuevo)
        public int? IdDocumento { get; set; }

        [Required(ErrorMessage = "El título de la tesis es obligatorio")]
        [Display(Name = "Título de la tesis")]
        public string TituloTesis { get; set; } = string.Empty;

        [Display(Name = "Sede")]
        public int? IdSede { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una modalidad.")]
        [Display(Name = "Modalidad")]
        public int? IdModalidad { get; set; }

        [Required(ErrorMessage = "El número de resolución es obligatorio")]
        [Display(Name = "Nº de resolución")]
        public string NumeroResolucion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de emisión es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de emisión")]
        public DateTime? FechaEmision { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Seleccione el tipo de resolución")]
        [Display(Name = "Tipo de resolución")]
        public int IdTipoResolucion { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de trámite")]
        [Display(Name = "Tipo de trámite")]
        public int IdTipoTramite { get; set; }

        // Datos de sustentación (opcionales). Se guardan en la tesis.
        // Estado vacío => "N/D"; fecha vacía => sin fecha.
        [Display(Name = "Estado de sustentación")]
        public string? EstadoSustentacion { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de sustentación")]
        public DateTime? FechaSustentacion { get; set; }

        // Identificadores de autoridades (pueden ser nulos según el trámite)
        public int? IdDocenteAsesor { get; set; }
        public int? IdDocentePresidente { get; set; }
        public int? IdDocenteSecretario { get; set; }
        public int? IdDocenteVocal { get; set; }
        public bool AsesorEsVocalPre2024 { get; set; }

        // Mapeo dinámico de lista de estudiantes
        public List<EstudianteInputDto> Estudiantes { get; set; } = new List<EstudianteInputDto>();

        // Propiedades auxiliares para precargar las etiquetas de Select2 vía AJAX JSON
        public string? NombreDocenteAsesor { get; set; }
        public string? NombreDocentePresidente { get; set; }
        public string? NombreDocenteSecretario { get; set; }
        public string? NombreDocenteVocal { get; set; }
    }
}