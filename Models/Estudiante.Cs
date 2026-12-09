using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaTesis.Models
{
    [Table("estudiante")]
    public class Estudiante
    {
        [Key]
        [Column("id_estudiante")]
        public int IdEstudiante { get; set; }

        [Column("nombres")]
        public string Nombres { get; set; } = string.Empty;

        [Column("apellidos")]
        public string Apellidos { get; set; } = string.Empty;

        // Propiedad opcional para transporte en memoria/DTO si fuera necesaria,
        // sin impacto ni consulta sobre la base de datos
        [NotMapped]
        public string? Codigo { get; set; }
    }
}