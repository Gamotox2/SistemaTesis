using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaTesis.Models
{
    [Table("resolucion_docente_cargo")]
    public class ResolucionDocenteCargo
    {
        [Column("id_resolucion")]
        public int IdResolucion { get; set; }

        [Column("id_docente")]
        public int IdDocente { get; set; }

        [Column("id_cargo")]
        public int IdCargo { get; set; } // O id_tipo_cargo según tu BD
    }
}