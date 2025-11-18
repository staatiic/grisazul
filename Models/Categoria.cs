using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("categoria")] // coincide con la tabla en PostgreSQL (todo minúscula)
    public class Categoria
    {
        [Key]
        [Column("id_categoria")]
        public int IdCategoria { get; set; }

        [Required]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Column("id_categoria_padre")]
        public int? IdCategoriaPadre { get; set; }

        [ForeignKey("IdCategoriaPadre")]
        public Categoria? CategoriaPadre { get; set; }

        public ICollection<Categoria>? SubCategorias { get; set; }
        public ICollection<Producto>? Productos { get; set; }
    }
}
