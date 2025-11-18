using System.ComponentModel.DataAnnotations;

namespace grisazul.Models.ViewModels
{
    public class DireccionFormViewModel
    {
        public int? IdDireccion { get; set; }

        [Required]
        [Display(Name = "Calle")]
        public string Calle { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Número")]
        public string Numero { get; set; } = string.Empty;

        public string? Colonia { get; set; }

        [Display(Name = "Código Postal")]
        public string? CodigoPostal { get; set; }

        [Required]
        public string Ciudad { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = string.Empty;

        [Required]
        [Display(Name = "País")]
        public string Pais { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Tipo de dirección")]
        [RegularExpression("^(envio|facturacion|principal)$", ErrorMessage = "Selecciona un tipo válido")]
        public string TipoDireccion { get; set; } = "envio";

        [Display(Name = "Hacer predeterminada")]
        public bool EsDefault { get; set; }
    }
}

