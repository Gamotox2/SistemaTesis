using System.ComponentModel.DataAnnotations;

namespace SistemaTesis.Models
{
    public class Sede
    {
        [Key]
        public int IdSede { get; set; }

        [Required]
        public string NombreSede { get; set; } = string.Empty;
    }
}