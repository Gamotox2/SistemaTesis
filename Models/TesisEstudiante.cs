using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaTesis.Models
{
    [Table("tesis_estudiante")] // <--- ¡Fuerza a que apunte exactamente al nombre en singular de tu base de datos!
    public class TesisEstudiante
    {
        [Column("id_tesis")]
        public int IdTesis { get; set; }

        [ForeignKey("IdTesis")]
        public virtual Tesis? Tesis { get; set; }

        [Column("id_estudiante")]
        public int IdEstudiante { get; set; }

        [ForeignKey("IdEstudiante")]
        public virtual Estudiante? Estudiante { get; set; }
    }
}