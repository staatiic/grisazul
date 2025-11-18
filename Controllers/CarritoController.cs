using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using grisazul.Data;
using grisazul.Models;
using Microsoft.AspNetCore.Http;

namespace grisazul.Controllers
{
    public class CarritoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CarritoController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int? ObtenerUsuarioId() => HttpContext.Session.GetInt32("UsuarioId");

        private bool EsAdministrador() => string.Equals(HttpContext.Session.GetString("UsuarioRol"), "Administrador", StringComparison.OrdinalIgnoreCase);

        private IActionResult SolicitarLogin()
        {
            TempData["Mensaje"] = "Inicia sesión para gestionar tu carrito.";
            return RedirectToAction("Login", "Usuario");
        }

        private async Task<Carrito> ObtenerOCrearCarritoAsync(int usuarioId)
        {
            var carrito = await _context.Carritos
                .Include(c => c.Items)
                    .ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(c => c.IdUsuario == usuarioId);

            if (carrito != null)
            {
                return carrito;
            }

            carrito = new Carrito
            {
                IdUsuario = usuarioId,
                FechaCreacion = DateTime.UtcNow,
                FechaUltimaActualizacion = DateTime.UtcNow,
                Items = new System.Collections.Generic.List<ItemCarrito>()
            };

            _context.Carritos.Add(carrito);
            await _context.SaveChangesAsync();

            return carrito;
        }

        // Ver carrito
        public async Task<IActionResult> Index()
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            var esAdmin = EsAdministrador();
            ViewBag.EsAdmin = esAdmin;

            if (esAdmin)
            {
                TempData["Error"] = "Los administradores no utilizan carrito.";
                return RedirectToAction("Index", "Pedido");
            }

            var carrito = await _context.Carritos
                .Include(c => c.Items)
                    .ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(c => c.IdUsuario == usuarioId.Value);

            ViewBag.Mensaje = TempData["MensajeCarrito"];
            ViewBag.Error = TempData["ErrorCarrito"];

            return View(carrito);
        }

        // Agregar producto al carrito
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(int id)
        {
            if (EsAdministrador())
            {
                TempData["Error"] = "Los administradores no pueden modificar el carrito.";
                return RedirectToAction("Index", "Pedido");
            }

            return await AjustarCantidad(id, 1);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Incrementar(int id)
        {
            if (EsAdministrador())
            {
                TempData["Error"] = "Los administradores no pueden modificar el carrito.";
                return RedirectToAction("Index", "Pedido");
            }

            return await AjustarCantidad(id, 1);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Disminuir(int id)
        {
            if (EsAdministrador())
            {
                TempData["Error"] = "Los administradores no pueden modificar el carrito.";
                return RedirectToAction("Index", "Pedido");
            }

            return await AjustarCantidad(id, -1);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (EsAdministrador())
            {
                TempData["Error"] = "Los administradores no pueden modificar el carrito.";
                return RedirectToAction("Index", "Pedido");
            }

            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            var carrito = await _context.Carritos
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.IdUsuario == usuarioId.Value);

            if (carrito == null)
            {
                TempData["ErrorCarrito"] = "No encontramos tu carrito.";
                return RedirectToAction(nameof(Index));
            }

            var item = carrito.Items.FirstOrDefault(i => i.IdProducto == id);
            if (item == null)
            {
                TempData["ErrorCarrito"] = "El producto no está en tu carrito.";
                return RedirectToAction(nameof(Index));
            }

            _context.ItemsCarrito.Remove(item);
            carrito.FechaUltimaActualizacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["MensajeCarrito"] = "Producto eliminado del carrito.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> AjustarCantidad(int productoId, int diferencia)
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null)
            {
                TempData["ErrorCarrito"] = "No encontramos el producto seleccionado.";
                return RedirectToAction(nameof(Index));
            }

            if (producto.Stock <= 0 && diferencia > 0)
            {
                TempData["ErrorCarrito"] = "Este producto está agotado en este momento.";
                return RedirectToAction(nameof(Index));
            }

            var carrito = await ObtenerOCrearCarritoAsync(usuarioId.Value);
            await _context.Entry(carrito)
                .Collection(c => c.Items)
                .Query()
                .Include(i => i.Producto)
                .LoadAsync();

            var item = carrito.Items.FirstOrDefault(i => i.IdProducto == productoId);

            if (item == null)
            {
                if (diferencia <= 0)
                {
                    TempData["ErrorCarrito"] = "El producto no está en tu carrito.";
                    return RedirectToAction(nameof(Index));
                }

                var cantidadAgregar = Math.Max(1, diferencia);
                cantidadAgregar = Math.Min(cantidadAgregar, producto.Stock);

                if (cantidadAgregar <= 0)
                {
                    TempData["ErrorCarrito"] = "No hay stock disponible para este producto.";
                    return RedirectToAction(nameof(Index));
                }

                item = new ItemCarrito
                {
                    IdCarrito = carrito.IdCarrito,
                    IdProducto = productoId,
                    Cantidad = cantidadAgregar,
                    PrecioUnitarioAlMomento = producto.Precio
                };

                carrito.Items.Add(item);
                TempData["MensajeCarrito"] = cantidadAgregar < diferencia
                    ? $"Agregamos {cantidadAgregar} unidad(es); es el stock disponible."
                    : "Producto agregado al carrito.";
            }
            else
            {
                item.Cantidad += diferencia;

                if (item.Cantidad <= 0)
                {
                    _context.ItemsCarrito.Remove(item);
                    TempData["MensajeCarrito"] = "Producto eliminado del carrito.";
                }
                else if (item.Cantidad > producto.Stock)
                {
                    item.Cantidad = producto.Stock;
                    TempData["ErrorCarrito"] = $"Solo hay {producto.Stock} unidad(es) disponibles de {producto.Nombre}.";
                }
                else
                {
                    TempData["MensajeCarrito"] = "Cantidad actualizada.";
                }
            }

            carrito.FechaUltimaActualizacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
