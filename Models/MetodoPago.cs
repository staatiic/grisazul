using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("metodo_pago")] // coincide con tu tabla PostgreSQL
    public class MetodoPago
    {
        [Key]
        [Column("id_metodo")]
        public int IdMetodo { get; set; }

        [Required]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("descripcion")]
        public string? Descripcion { get; set; }

        // Relación: un método de pago puede tener varios pedidos y pagos
        public ICollection<Pedido>? Pedidos { get; set; }
        public ICollection<Pago>? Pagos { get; set; }
    }
}
