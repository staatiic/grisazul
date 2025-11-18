using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("item_carrito")]
    public class ItemCarrito
    {
        [Key]
        [Column("id_item_carrito")]
        public int IdItemCarrito { get; set; }

        [Column("id_carrito")]
        public int IdCarrito { get; set; }

        [ForeignKey("IdCarrito")]
        public Carrito? Carrito { get; set; }

        [Column("id_producto")]
        public int IdProducto { get; set; }

        [ForeignKey("IdProducto")]
        public Producto? Producto { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; }

        [Column("precio_unitario_al_momento")]
        public decimal PrecioUnitarioAlMomento { get; set; }
    }
}
