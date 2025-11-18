using System.ComponentModel.DataAnnotations;

namespace grisazul.Models.ViewModels
{
    public class UsuarioAdminFormViewModel
    {
        public int? IdUsuario { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Phone]
        public string? Telefono { get; set; }

        [Required]
        [Display(Name = "Rol")]
        public string Rol { get; set; } = "Cliente";

        [Display(Name = "Activo")]
        public bool Estado { get; set; } = true;

        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden")]
        public string? ConfirmPassword { get; set; }
    }
}

