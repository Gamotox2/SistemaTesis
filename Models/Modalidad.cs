using System.ComponentModel.DataAnnotations;

namespace SistemaTesis.Models
{
    public class Modalidad
    {
        [Key]
        public int IdModalidad { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;
    }
}