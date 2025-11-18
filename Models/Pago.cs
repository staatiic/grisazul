using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("pago")]
    public class Pago
    {
        [Key]
        [Column("id_pago")]
        public int IdPago { get; set; }

        [Column("id_pedido")]
        public int IdPedido { get; set; }
        public Pedido? Pedido { get; set; }

        [Column("id_metodo")]
        public int IdMetodo { get; set; }
        public MetodoPago? MetodoPago { get; set; }

        [Column("monto", TypeName = "decimal(10,2)")]
        public decimal Monto { get; set; }

        [Column("fecha_pago")]
        public DateTime FechaPago { get; set; } = DateTime.UtcNow;

        [Column("estado_pago")]
        public string EstadoPago { get; set; } = "pendiente";

        [Column("referencia_transaccion")]
        public string? ReferenciaTransaccion { get; set; }

        [Column("comprobante_url")]
        public string? ComprobanteUrl { get; set; }

        public Factura? Factura { get; set; }
    }
}

