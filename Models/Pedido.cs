using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("pedido")]
    public class Pedido
    {
        [Key]
        [Column("id_pedido")]
        public int IdPedido { get; set; }

        [Column("id_cliente")]
        public int IdUsuario { get; set; }   // ← Cambiado a IdUsuario para coincidir con tu código
        public Usuario? Usuario { get; set; } // ← Cambiado a Usuario

        [Column("fecha_pedido")]
        public DateTime Fecha { get; set; } = DateTime.UtcNow; // ← Cambiado a Fecha

        [Column("estado")]
        public string Estado { get; set; } = "pendiente";

        [Column("total")]
        public decimal Total { get; set; }

        [Column("id_metodo")]
        public int IdMetodo { get; set; }
        public MetodoPago? MetodoPago { get; set; }

        [Column("id_direccion_envio")]
        public int? IdDireccionEnvio { get; set; }
        public Direccion? DireccionEnvio { get; set; }

        [Column("id_direccion_facturacion")]
        public int? IdDireccionFacturacion { get; set; }
        public Direccion? DireccionFacturacion { get; set; }

        public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();

        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}
