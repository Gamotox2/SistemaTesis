using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaTesis.Models
{
    [Table("docente")] // Nombre exacto de la tabla en tu BD de PostgreSQL
    public class Docente
    {
        [Key]
        [Column("id_docente")]
        public int IdDocente { get; set; }

        [Column("numero_orden")]
        public int? NumeroOrden { get; set; }

        [Column("nombres")]
        public string Nombres { get; set; } = string.Empty;

        [Column("apellidos")]
        public string Apellidos { get; set; } = string.Empty;
    }
}