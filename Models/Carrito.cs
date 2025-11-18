using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("carrito")]
    public class Carrito
    {
        [Key]
        [Column("id_carrito")]
        public int IdCarrito { get; set; }

        [Column("id_usuario")]
        public int? IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Column("fecha_ultima_actualizacion")]
        public DateTime FechaUltimaActualizacion { get; set; } = DateTime.UtcNow;

        // Relación: un carrito puede tener varios items
        public ICollection<ItemCarrito> Items { get; set; } = new List<ItemCarrito>();
    }
}
