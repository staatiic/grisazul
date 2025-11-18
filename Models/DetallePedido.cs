using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("detalle_pedido")]
    public class DetallePedido
    {
        [Key]
        [Column("id_detalle")]
        public int IdDetalle { get; set; }

        [ForeignKey("Pedido")]
        [Column("id_pedido")]
        public int IdPedido { get; set; }
        public Pedido? Pedido { get; set; }

        [ForeignKey("Producto")]
        [Column("id_producto")]
        public int IdProducto { get; set; }
        public Producto? Producto { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; }

        [Column("subtotal", TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }
    }
}
