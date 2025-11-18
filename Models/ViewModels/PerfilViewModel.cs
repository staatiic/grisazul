using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace grisazul.Models.ViewModels
{
    public class PerfilViewModel
    {
        public int IdUsuario { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string Rol { get; set; } = "Cliente";

        public string? Telefono { get; set; }

        public IEnumerable<Direccion> Direcciones { get; set; } = new List<Direccion>();

        public IEnumerable<PedidoResumenViewModel> Pedidos { get; set; } = new List<PedidoResumenViewModel>();
    }

    public class PedidoResumenViewModel
    {
        public int IdPedido { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = "pendiente";
        public decimal Total { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public int TotalProductos { get; set; }
    }

    public class PerfilEdicionViewModel
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [Display(Name = "Apellido")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Correo { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }
    }

    public class PerfilAdminViewModel
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Rol { get; set; } = "Administrador";

        public int TotalProductos { get; set; }
        public int TotalCategorias { get; set; }
        public int TotalUsuarios { get; set; }
        public int TotalClientesActivos { get; set; }
        public int TotalPedidos { get; set; }
        public int PedidosPendientes { get; set; }

        public IEnumerable<PedidoResumenViewModel> PedidosRecientes { get; set; } = new List<PedidoResumenViewModel>();
    }
}

