using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace grisazul.Models
{
    [Table("factura")]
    public class Factura
    {
        [Key]
        [Column("id_factura")]
        public int IdFactura { get; set; }

        [Column("id_pago")]
        public int IdPago { get; set; }
        public Pago? Pago { get; set; }

        [Column("fecha_emision")]
        public DateTime FechaEmision { get; set; } = DateTime.UtcNow;

        [Column("archivo_pdf")]
        public string? ArchivoPdf { get; set; }

        [Column("rfc")]
        [MaxLength(13)]
        public string? Rfc { get; set; }
    }
}

