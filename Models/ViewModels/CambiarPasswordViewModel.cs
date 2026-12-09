using System.ComponentModel.DataAnnotations;

namespace SistemaTesis.Models.ViewModels
{
    public class CambiarPasswordViewModel
    {
        [Required(ErrorMessage = "Debe ingresar su contraseña actual.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string PasswordActual { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar la nueva contraseña.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La nueva contraseña debe tener al menos {2} caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string NuevoPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe confirmar la nueva contraseña.")]
        [DataType(DataType.Password)]
        [Compare("NuevoPassword", ErrorMessage = "La nueva contraseña y su confirmación no coinciden.")]
        [Display(Name = "Confirmar nueva contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}
