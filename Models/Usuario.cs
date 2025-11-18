using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("usuario")] // nombre de la tabla en minúscula
    public class Usuario
    {
        [Key]
        [Column("id_usuario")]
        public int Id_Usuario { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        [Column("apellido")]
        public string Apellido { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        [Column("correo")]
        public string Correo { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        [Column("contraseña")]
        public string Contraseña { get; set; } = null!;

        [Phone(ErrorMessage = "Ingresa un teléfono válido")]
        [Required]
        [MaxLength(15)]
        [Column("telefono")]
        public string? Telefono { get; set; }

        [MaxLength(20)]
        [Column("rol")]
        public string Rol { get; set; } = "Cliente";

        [Column("estado")]
        public bool Estado { get; set; } = true;

        public ICollection<Direccion> Direcciones { get; set; } = new List<Direccion>();

        public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}
