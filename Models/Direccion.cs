using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("direccion")]
    public class Direccion
    {
        [Key]
        [Column("id_direccion")]
        public int IdDireccion { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }
        public Usuario? Usuario { get; set; }

        [Column("calle")]
        [Required]
        public string? Calle { get; set; }

        [Column("numero")]
        [Required]
        public string? Numero { get; set; }

        [Column("colonia")]
        public string? Colonia { get; set; }

        [Column("codigo_postal")]
        public string? CodigoPostal { get; set; }

        [Column("ciudad")]
        [Required]
        public string? Ciudad { get; set; }

        [Column("estado")]
        [Required]
        public string? Estado { get; set; }

        [Column("pais")]
        [Required]
        public string? Pais { get; set; }

        [Column("tipo_direccion")]
        public string TipoDireccion { get; set; } = "envio";

        [Column("es_default")]
        public bool EsDefault { get; set; } = false;
    }
}
