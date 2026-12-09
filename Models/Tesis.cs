using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaTesis.Models
{
    [Table("tesis")]
    public class Tesis
    {
        [Key]
        [Column("id_tesis")]
        public int IdTesis { get; set; }

        [Required]
        [Column("titulo")]
        public string Titulo { get; set; } = string.Empty;

        [Column("anio_sustentacion")]
        public int? AnioSustentacion { get; set; }

        // Opcionales: si no se registran, el estado queda como "N/D" y la fecha como nula
        [Column("estado_sustentacion")]
        public string? EstadoSustentacion { get; set; }

        [Column("fecha_sustentacion", TypeName = "date")]
        public DateTime? FechaSustentacion { get; set; }

        [Column("id_modalidad")]
        public int IdModalidad { get; set; }
        
        [ForeignKey("IdModalidad")]
        public virtual Modalidad? Modalidad { get; set; }

        [Column("id_sede")]
        public int IdSede { get; set; }
        
        [ForeignKey("IdSede")]
        public virtual Sede? Sede { get; set; }

        // Propiedad de navegación indispensable para TesisEstudiantes
        public virtual ICollection<TesisEstudiante> TesisEstudiantes { get; set; } = new List<TesisEstudiante>();
    }
}