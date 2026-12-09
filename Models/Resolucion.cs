using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaTesis.Models
{
    [Table("resolucion")]
    public class Resolucion
    {
        [Key]
        [Column("id_resolucion")]
        public int IdDocumento { get; set; }

        [Required]
        [Column("numero_resolucion")]
        public string NumeroResolucion { get; set; } = string.Empty;

        [Column("fecha_emision")]
        public DateTime? FechaEmision { get; set; }

        [Column("id_tipo_resolucion")]
        public int IdTipoResolucion { get; set; }

        [Column("id_tipo_tramite")]
        public int IdTipoTramite { get; set; }

        [Column("id_tesis")]
        public int? IdTesis { get; set; }

        [ForeignKey("IdTesis")]
        public virtual Tesis? Tesis { get; set; }
    }
}