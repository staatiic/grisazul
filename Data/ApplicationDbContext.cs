using Microsoft.EntityFrameworkCore;
using grisazul.Models;

namespace grisazul.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet con nombre en mayúscula para EF
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Carrito> Carritos { get; set; }
        public DbSet<ItemCarrito> ItemsCarrito { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedido { get; set; }
        public DbSet<MetodoPago> MetodosPago { get; set; }
        public DbSet<Direccion> Direcciones { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Factura> Facturas { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuraciones adicionales si se necesitan
            modelBuilder.Entity<Usuario>()
                .Property(u => u.Rol)
                .HasDefaultValue("Cliente");

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Estado)
                .HasDefaultValue(true);

            modelBuilder.Entity<Direccion>()
                .HasOne(d => d.Usuario)
                .WithMany(u => u.Direcciones)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.DireccionEnvio)
                .WithMany()
                .HasForeignKey(p => p.IdDireccionEnvio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.DireccionFacturacion)
                .WithMany()
                .HasForeignKey(p => p.IdDireccionFacturacion)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Pedidos)
                .HasForeignKey(p => p.IdUsuario);

            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.MetodoPago)
                .WithMany(mp => mp.Pedidos)
                .HasForeignKey(p => p.IdMetodo);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Pedido)
                .WithMany(ped => ped.Pagos)
                .HasForeignKey(p => p.IdPedido);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.MetodoPago)
                .WithMany(mp => mp.Pagos)
                .HasForeignKey(p => p.IdMetodo);

            modelBuilder.Entity<Factura>()
                .HasOne(f => f.Pago)
                .WithOne(p => p.Factura)
                .HasForeignKey<Factura>(f => f.IdPago);

            modelBuilder.Entity<MetodoPago>().HasData(
                new MetodoPago { IdMetodo = 1, Nombre = "Efectivo", Descripcion = "Pago contra entrega confirmado vía WhatsApp y correo" }
            );
        }
    }
}
