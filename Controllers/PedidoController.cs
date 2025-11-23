using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using grisazul.Data;
using grisazul.Models;
using Microsoft.AspNetCore.Http;
using grisazul.Models.ViewModels;
using grisazul.Filters;
using grisazul.Notificaciones;

namespace grisazul.Controllers
{
    public class PedidoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PedidoController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int? ObtenerUsuarioId() => HttpContext.Session.GetInt32("UsuarioId");

        private IActionResult SolicitarLogin()
        {
            TempData["Mensaje"] = "Inicia sesión para revisar tus pedidos.";
            return RedirectToAction("Login", "Usuario");
        }

        private bool EsAdministrador()
        {
            var rol = HttpContext.Session.GetString("UsuarioRol");
            return string.Equals(rol, "Administrador", StringComparison.OrdinalIgnoreCase);
        }

        // LISTAR PEDIDOS
        public async Task<IActionResult> Index()
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            IQueryable<Pedido> consulta = _context.Pedidos
                .Include(p => p.MetodoPago)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .Include(p => p.Pagos)
                .OrderByDescending(p => p.Fecha);

            if (EsAdministrador())
            {
                consulta = consulta.Include(p => p.Usuario);
            }
            else
            {
                consulta = consulta.Where(p => p.IdUsuario == usuarioId.Value);
            }

            ViewBag.EsAdmin = EsAdministrador();
            ViewBag.EstadosPedido = new[] { "pendiente", "confirmado", "en proceso", "entregado", "cancelado" };
            ViewBag.EstadosPago = new[] { "pendiente", "confirmado", "fallido" };

            var pedidos = await consulta.ToListAsync();
            return View(pedidos);
        }

        // DETALLES DEL PEDIDO
        public async Task<IActionResult> Detalles(int id)
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            IQueryable<Pedido> consulta = _context.Pedidos
                .Include(p => p.MetodoPago)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .Include(p => p.Pagos);

            if (EsAdministrador())
            {
                consulta = consulta.Include(p => p.Usuario)
                    .Where(p => p.IdPedido == id);
            }
            else
            {
                consulta = consulta.Where(p => p.IdPedido == id && p.IdUsuario == usuarioId.Value);
            }

            var pedido = await consulta.FirstOrDefaultAsync();

            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // CONFIRMAR PEDIDO (mostrar página antes de crear)
        [HttpGet]
        public async Task<IActionResult> Confirmar()
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            if (EsAdministrador())
            {
                TempData["Error"] = "Los administradores solo pueden visualizar pedidos.";
                return RedirectToAction(nameof(Index));
            }

            var modelo = await ConstruirModeloConfirmacion(usuarioId.Value);
            if (modelo == null)
            {
                if (TempData.ContainsKey("ErrorPerfil"))
                {
                    return RedirectToAction("Index", "Perfil");
                }

                return RedirectToAction("Index", "Carrito");
            }

            return View(modelo);
        }

        // CREAR PEDIDO (guardar en base de datos)
        [HttpPost]
        public async Task<IActionResult> Crear(ConfirmarPedidoViewModel modelo)
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            if (EsAdministrador())
            {
                TempData["Error"] = "Los administradores no pueden crear pedidos desde el panel.";
                return RedirectToAction(nameof(Index));
            }

            var carrito = await _context.Carritos
                .Include(c => c.Items)
                    .ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(c => c.IdUsuario == usuarioId.Value);

            if (carrito == null || !carrito.Items.Any())
            {
                TempData["ErrorCarrito"] = "Tu carrito esta vacio.";
                return RedirectToAction("Index", "Carrito");
            }

            if (!ModelState.IsValid)
            {
                var modeloConDatos = await ConstruirModeloConfirmacion(usuarioId.Value, modelo);
                if (modeloConDatos == null)
                {
                    TempData["ErrorCarrito"] = "Necesitas agregar productos al carrito.";
                    return RedirectToAction("Index", "Carrito");
                }

                return View("Confirmar", modeloConDatos);
            }

            foreach (var item in carrito.Items)
            {
                if (item.Producto == null)
                {
                    item.Producto = await _context.Productos.FindAsync(item.IdProducto);
                }

                if (item.Producto == null)
                {
                    ModelState.AddModelError(string.Empty, "Uno de los productos ya no está disponible.");
                    break;
                }

                if (item.Producto.Stock < item.Cantidad)
                {
                    ModelState.AddModelError(string.Empty, $"{item.Producto.Nombre} solo cuenta con {item.Producto.Stock} unidad(es) disponibles.");
                }
            }

            if (!ModelState.IsValid)
            {
                var modeloConDatos = await ConstruirModeloConfirmacion(usuarioId.Value, modelo);
                return View("Confirmar", modeloConDatos!);
            }

            var direccionesUsuario = await _context.Direcciones
                .Where(d => d.IdUsuario == usuarioId.Value)
                .ToListAsync();

            if (!direccionesUsuario.Any())
            {
                TempData["ErrorPerfil"] = "Agrega una direccion antes de confirmar tu pedido.";
                return RedirectToAction("Index", "Perfil");
            }

            if (!direccionesUsuario.Any(d => d.IdDireccion == modelo.IdDireccionEnvioSeleccionada))
            {
                ModelState.AddModelError(nameof(modelo.IdDireccionEnvioSeleccionada), "Selecciona una dirección válida.");
            }

            if (!direccionesUsuario.Any(d => d.IdDireccion == modelo.IdDireccionFacturacionSeleccionada))
            {
                ModelState.AddModelError(nameof(modelo.IdDireccionFacturacionSeleccionada), "Selecciona una dirección válida.");
            }

            if (!ModelState.IsValid)
            {
                var modeloConDatos = await ConstruirModeloConfirmacion(usuarioId.Value, modelo);
                return View("Confirmar", modeloConDatos!);
            }

            var metodoPago = await _context.MetodosPago.FindAsync(modelo.IdMetodoSeleccionado);
            if (metodoPago == null)
            {
                ModelState.AddModelError(nameof(modelo.IdMetodoSeleccionado), "Selecciona un método de pago válido.");
                var modeloConDatos = await ConstruirModeloConfirmacion(usuarioId.Value, modelo);
                return View("Confirmar", modeloConDatos!);
            }

            var totalPedido = carrito.Items.Sum(i => i.PrecioUnitarioAlMomento * i.Cantidad);

            var nuevoPedido = new Pedido
            {
                IdUsuario = usuarioId.Value,
                Fecha = DateTime.UtcNow,
                Estado = "pendiente",
                Total = totalPedido,
                IdMetodo = modelo.IdMetodoSeleccionado!.Value,
                IdDireccionEnvio = modelo.IdDireccionEnvioSeleccionada,
                IdDireccionFacturacion = modelo.IdDireccionFacturacionSeleccionada,
                Detalles = carrito.Items.Select(i => new DetallePedido
                {
                    IdProducto = i.IdProducto,
                    Cantidad = i.Cantidad,
                    Subtotal = i.PrecioUnitarioAlMomento * i.Cantidad
                }).ToList()
            };

            // Actualizar stock de productos
            foreach (var item in carrito.Items)
            {
                var producto = await _context.Productos.FindAsync(item.IdProducto);
                if (producto != null)
                {
                    producto.Stock = Math.Max(0, producto.Stock - item.Cantidad);
                    _context.Productos.Update(producto);
                }
            }

            _context.Pedidos.Add(nuevoPedido);
            await _context.SaveChangesAsync();

            // Vaciar carrito después del pedido
            _context.ItemsCarrito.RemoveRange(carrito.Items);
            await _context.SaveChangesAsync();

            // Crear registro de pago pendiente
            var pago = new Pago
            {
                IdPedido = nuevoPedido.IdPedido,
                IdMetodo = modelo.IdMetodoSeleccionado.Value,
                Monto = totalPedido,
                FechaPago = DateTime.UtcNow,
                EstadoPago = "pendiente"
            };

            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();

            await PedidoNotificador.EnviarConfirmacionWhatsAppAsync(nuevoPedido);

            // Redirigir a la vista de confirmación exitosa
            return RedirectToAction("Exito", new { id = nuevoPedido.IdPedido });
        }

        // PEDIDO EXITOSO
        public IActionResult Exito(int id)
        {
            ViewBag.IdPedido = id;
            return View();
        }

        [HttpPost]
        [RequireRole("Administrador")]
        public async Task<IActionResult> ActualizarEstado(int id, string estado, string? estadoPago)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Pagos)
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null)
            {
                return NotFound();
            }

            if (!new[] { "pendiente", "confirmado", "en proceso", "entregado", "cancelado" }.Contains(estado))
            {
                TempData["Error"] = "Estado de pedido no valido.";
                return RedirectToAction(nameof(Index));
            }

            pedido.Estado = estado;

            if (!string.IsNullOrWhiteSpace(estadoPago))
            {
                var estadoPagoNormalizado = estadoPago.ToLowerInvariant();
                if (new[] { "pendiente", "confirmado", "fallido" }.Contains(estadoPagoNormalizado))
                {
                    var pago = pedido.Pagos.OrderByDescending(p => p.FechaPago).FirstOrDefault();
                    if (pago != null)
                    {
                        pago.EstadoPago = estadoPagoNormalizado;
                    }
                }
            }

            await _context.SaveChangesAsync();

            if (estado == "confirmado")
            {
                await PedidoNotificador.EnviarConfirmacionWhatsAppAsync(pedido);
            }

            TempData["Mensaje"] = "Pedido actualizado.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<ConfirmarPedidoViewModel?> ConstruirModeloConfirmacion(int usuarioId, ConfirmarPedidoViewModel? modeloBase = null)
        {
            var carrito = await _context.Carritos
                .Include(c => c.Items)
                    .ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(c => c.IdUsuario == usuarioId);

            if (carrito == null || !carrito.Items.Any())
            {
                TempData["ErrorCarrito"] = "Tu carrito está vacío.";
                return null;
            }

            var direcciones = await _context.Direcciones
                .Where(d => d.IdUsuario == usuarioId)
                .OrderByDescending(d => d.EsDefault)
                .ThenBy(d => d.TipoDireccion)
                .ToListAsync();

            if (!direcciones.Any())
            {
                TempData["ErrorPerfil"] = "Agrega al menos una direccion para continuar.";
                return null;
            }

            var metodosPago = await _context.MetodosPago
                .Where(mp => mp.Nombre.ToLower().Contains("efectivo"))
                .OrderBy(mp => mp.Nombre)
                .ToListAsync();

            if (!metodosPago.Any())
            {
                TempData["ErrorCarrito"] = "No hay metodos de pago activos. Contacta al administrador.";
                return null;
            }

            var modelo = modeloBase ?? new ConfirmarPedidoViewModel();
            modelo.Carrito = carrito;
            modelo.Direcciones = direcciones;
            modelo.MetodosPago = metodosPago;

            modelo.IdDireccionEnvioSeleccionada ??= direcciones
                .Where(d => d.TipoDireccion == "envio")
                .OrderByDescending(d => d.EsDefault)
                .Select(d => (int?)d.IdDireccion)
                .FirstOrDefault()
                ?? direcciones
                    .OrderByDescending(d => d.EsDefault)
                    .Select(d => (int?)d.IdDireccion)
                    .FirstOrDefault();

            modelo.IdDireccionFacturacionSeleccionada ??= direcciones
                .Where(d => d.TipoDireccion == "facturacion")
                .OrderByDescending(d => d.EsDefault)
                .Select(d => (int?)d.IdDireccion)
                .FirstOrDefault()
                ?? modelo.IdDireccionEnvioSeleccionada;

            modelo.IdMetodoSeleccionado ??= metodosPago.FirstOrDefault()?.IdMetodo;

            return modelo;
        }
    }
}
