using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace grisazul.Models.ViewModels
{
    public class ConfirmarPedidoViewModel
    {
        [ValidateNever]
        public Carrito Carrito { get; set; } = new Carrito();

        [ValidateNever]
        public IEnumerable<Direccion> Direcciones { get; set; } = new List<Direccion>();

        [Required(ErrorMessage = "Selecciona una dirección de envío")]
        [Display(Name = "Dirección de envío")]
        public int? IdDireccionEnvioSeleccionada { get; set; }

        [Required(ErrorMessage = "Selecciona una dirección de facturación")]
        [Display(Name = "Dirección de facturación")]
        public int? IdDireccionFacturacionSeleccionada { get; set; }

        [ValidateNever]
        public IEnumerable<MetodoPago> MetodosPago { get; set; } = new List<MetodoPago>();

        [Required(ErrorMessage = "Selecciona un método de pago")]
        [Display(Name = "Método de pago")]
        public int? IdMetodoSeleccionado { get; set; }

        public decimal Total => Carrito.Items.Sum(i => i.Cantidad * i.PrecioUnitarioAlMomento);
    }
}

