using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using grisazul.Data;
using grisazul.Models;
using grisazul.Models.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace grisazul.Controllers
{
    public class PerfilController : Controller
    {
        private readonly ApplicationDbContext _context;
        private static readonly string[] TiposDireccionPermitidos = new[] { "envio", "facturacion", "principal" };

        public PerfilController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int? ObtenerUsuarioId() => HttpContext.Session.GetInt32("UsuarioId");

        private IActionResult SolicitarLogin()
        {
            TempData["Mensaje"] = "Inicia sesión para continuar";
            return RedirectToAction("Login", "Usuario");
        }

        private bool EsAdministradorActual()
        {
            var rol = HttpContext.Session.GetString("UsuarioRol");
            return string.Equals(rol, "Administrador", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<IActionResult> Index()
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            var usuario = await _context.Usuarios
                .Include(u => u.Direcciones)
                .Include(u => u.Pedidos)
                    .ThenInclude(p => p.MetodoPago)
                .Include(u => u.Pedidos)
                    .ThenInclude(p => p.Detalles)
                .FirstOrDefaultAsync(u => u.Id_Usuario == usuarioId.Value);

            if (usuario == null)
            {
                HttpContext.Session.Clear();
                return SolicitarLogin();
            }

            if (string.Equals(usuario.Rol, "Administrador", StringComparison.OrdinalIgnoreCase))
            {
                var totalProductos = await _context.Productos.CountAsync();
                var totalCategorias = await _context.Categorias.CountAsync();
                var totalUsuarios = await _context.Usuarios.CountAsync();
                var totalClientesActivos = await _context.Usuarios.CountAsync(u => u.Rol == "Cliente" && u.Estado);
                var totalPedidos = await _context.Pedidos.CountAsync();
                var pedidosPendientes = await _context.Pedidos.CountAsync(p => p.Estado == "pendiente" || p.Estado == "en proceso" || p.Estado == "confirmado");

                var pedidosRecientes = await _context.Pedidos
                    .Include(p => p.MetodoPago)
                    .OrderByDescending(p => p.Fecha)
                    .Take(5)
                    .Select(p => new PedidoResumenViewModel
                    {
                        IdPedido = p.IdPedido,
                        Fecha = p.Fecha,
                        Estado = p.Estado,
                        Total = p.Total,
                        MetodoPago = p.MetodoPago != null ? p.MetodoPago.Nombre : "Sin método",
                        TotalProductos = p.Detalles.Sum(d => d.Cantidad)
                    })
                    .ToListAsync();

                var modeloAdmin = new PerfilAdminViewModel
                {
                    IdUsuario = usuario.Id_Usuario,
                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Correo = usuario.Correo,
                    TotalProductos = totalProductos,
                    TotalCategorias = totalCategorias,
                    TotalUsuarios = totalUsuarios,
                    TotalClientesActivos = totalClientesActivos,
                    TotalPedidos = totalPedidos,
                    PedidosPendientes = pedidosPendientes,
                    PedidosRecientes = pedidosRecientes
                };

                ViewBag.Mensaje = TempData["MensajePerfil"];
                ViewBag.Error = TempData["ErrorPerfil"];

                return View("Admin", modeloAdmin);
            }

            var pedidos = usuario.Pedidos
                .OrderByDescending(p => p.Fecha)
                .Take(5)
                .Select(p => new PedidoResumenViewModel
                {
                    IdPedido = p.IdPedido,
                    Fecha = p.Fecha,
                    Estado = p.Estado,
                    Total = p.Total,
                    MetodoPago = p.MetodoPago?.Nombre ?? "Sin método",
                    TotalProductos = p.Detalles.Sum(d => d.Cantidad)
                })
                .ToList();

            var modelo = new PerfilViewModel
            {
                IdUsuario = usuario.Id_Usuario,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Correo = usuario.Correo,
                Telefono = usuario.Telefono,
                Rol = usuario.Rol,
                Direcciones = usuario.Direcciones
                    .OrderByDescending(d => d.EsDefault)
                    .ThenBy(d => d.TipoDireccion)
                    .ThenBy(d => d.Calle)
                    .ToList(),
                Pedidos = pedidos
            };

            ViewBag.Mensaje = TempData["MensajePerfil"];
            ViewBag.Error = TempData["ErrorPerfil"];

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Editar()
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            var usuario = await _context.Usuarios.FindAsync(usuarioId.Value);
            if (usuario == null)
            {
                return NotFound();
            }

            var modelo = new PerfilEdicionViewModel
            {
                IdUsuario = usuario.Id_Usuario,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Correo = usuario.Correo,
                Telefono = usuario.Telefono
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(PerfilEdicionViewModel modelo)
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue || usuarioId.Value != modelo.IdUsuario)
            {
                return SolicitarLogin();
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var usuario = await _context.Usuarios.FindAsync(usuarioId.Value);
            if (usuario == null)
            {
                return NotFound();
            }

            usuario.Nombre = modelo.Nombre;
            usuario.Apellido = modelo.Apellido;
            usuario.Correo = modelo.Correo;
            usuario.Telefono = modelo.Telefono;

            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre);
            TempData["MensajePerfil"] = "Perfil actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CrearDireccion()
        {
            if (!ObtenerUsuarioId().HasValue)
            {
                return SolicitarLogin();
            }

            if (EsAdministradorActual())
            {
                TempData["ErrorPerfil"] = "Los administradores no gestionan direcciones desde este perfil.";
                return RedirectToAction(nameof(Index));
            }

            return View(new DireccionFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearDireccion(DireccionFormViewModel modelo)
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            if (EsAdministradorActual())
            {
                TempData["ErrorPerfil"] = "Los administradores no gestionan direcciones desde este perfil.";
                return RedirectToAction(nameof(Index));
            }

            NormalizarTipoDireccion(modelo);

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var direccion = new Direccion
            {
                IdUsuario = usuarioId.Value,
                Calle = modelo.Calle,
                Numero = modelo.Numero,
                Colonia = modelo.Colonia,
                CodigoPostal = modelo.CodigoPostal,
                Ciudad = modelo.Ciudad,
                Estado = modelo.Estado,
                Pais = modelo.Pais,
                TipoDireccion = modelo.TipoDireccion,
                EsDefault = modelo.EsDefault
            };

            if (modelo.EsDefault)
            {
                await DesmarcarDireccionesDefault(usuarioId.Value, modelo.TipoDireccion);
            }

            _context.Direcciones.Add(direccion);
            await _context.SaveChangesAsync();

            TempData["MensajePerfil"] = "Dirección guardada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditarDireccion(int id)
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            if (EsAdministradorActual())
            {
                TempData["ErrorPerfil"] = "Los administradores no gestionan direcciones desde este perfil.";
                return RedirectToAction(nameof(Index));
            }

            var direccion = await _context.Direcciones.FirstOrDefaultAsync(d => d.IdDireccion == id && d.IdUsuario == usuarioId.Value);
            if (direccion == null)
            {
                return NotFound();
            }

            var modelo = new DireccionFormViewModel
            {
                IdDireccion = direccion.IdDireccion,
                Calle = direccion.Calle ?? string.Empty,
                Numero = direccion.Numero ?? string.Empty,
                Colonia = direccion.Colonia,
                CodigoPostal = direccion.CodigoPostal,
                Ciudad = direccion.Ciudad ?? string.Empty,
                Estado = direccion.Estado ?? string.Empty,
                Pais = direccion.Pais ?? string.Empty,
                TipoDireccion = direccion.TipoDireccion,
                EsDefault = direccion.EsDefault
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarDireccion(int id, DireccionFormViewModel modelo)
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            if (EsAdministradorActual())
            {
                TempData["ErrorPerfil"] = "Los administradores no gestionan direcciones desde este perfil.";
                return RedirectToAction(nameof(Index));
            }

            if (modelo.IdDireccion != id)
            {
                return BadRequest();
            }

            NormalizarTipoDireccion(modelo);

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var direccion = await _context.Direcciones.FirstOrDefaultAsync(d => d.IdDireccion == id && d.IdUsuario == usuarioId.Value);
            if (direccion == null)
            {
                return NotFound();
            }

            direccion.Calle = modelo.Calle;
            direccion.Numero = modelo.Numero;
            direccion.Colonia = modelo.Colonia;
            direccion.CodigoPostal = modelo.CodigoPostal;
            direccion.Ciudad = modelo.Ciudad;
            direccion.Estado = modelo.Estado;
            direccion.Pais = modelo.Pais;
            direccion.TipoDireccion = modelo.TipoDireccion;

            var marcarDefault = modelo.EsDefault;

            if (marcarDefault)
            {
                await DesmarcarDireccionesDefault(usuarioId.Value, modelo.TipoDireccion, direccion.IdDireccion);
            }

            direccion.EsDefault = marcarDefault;

            await _context.SaveChangesAsync();

            TempData["MensajePerfil"] = "Dirección actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EstablecerDefault(int id)
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            if (EsAdministradorActual())
            {
                TempData["ErrorPerfil"] = "Los administradores no gestionan direcciones desde este perfil.";
                return RedirectToAction(nameof(Index));
            }

            var direccion = await _context.Direcciones.FirstOrDefaultAsync(d => d.IdDireccion == id && d.IdUsuario == usuarioId.Value);
            if (direccion == null)
            {
                TempData["ErrorPerfil"] = "La dirección seleccionada no existe.";
                return RedirectToAction(nameof(Index));
            }

            await DesmarcarDireccionesDefault(usuarioId.Value, direccion.TipoDireccion);

            direccion.EsDefault = true;
            await _context.SaveChangesAsync();

            TempData["MensajePerfil"] = "Dirección marcada como predeterminada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarDireccion(int id)
        {
            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
            {
                return SolicitarLogin();
            }

            if (EsAdministradorActual())
            {
                TempData["ErrorPerfil"] = "Los administradores no gestionan direcciones desde este perfil.";
                return RedirectToAction(nameof(Index));
            }

            var direccion = await _context.Direcciones.FirstOrDefaultAsync(d => d.IdDireccion == id && d.IdUsuario == usuarioId.Value);
            if (direccion == null)
            {
                TempData["ErrorPerfil"] = "No se encontró la dirección solicitada.";
                return RedirectToAction(nameof(Index));
            }

            _context.Direcciones.Remove(direccion);
            await _context.SaveChangesAsync();

            TempData["MensajePerfil"] = "Dirección eliminada.";
            return RedirectToAction(nameof(Index));
        }

        private async Task DesmarcarDireccionesDefault(int usuarioId, string tipoDireccion, int? excluirId = null)
        {
            var direcciones = await _context.Direcciones
                .Where(d => d.IdUsuario == usuarioId && d.TipoDireccion == tipoDireccion)
                .ToListAsync();

            foreach (var dir in direcciones)
            {
                if (excluirId.HasValue && dir.IdDireccion == excluirId.Value)
                {
                    continue;
                }

                dir.EsDefault = false;
            }
        }

        private void NormalizarTipoDireccion(DireccionFormViewModel modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.TipoDireccion))
            {
                modelo.TipoDireccion = "envio";
            }

            modelo.TipoDireccion = modelo.TipoDireccion.Trim().ToLowerInvariant();

            if (!TiposDireccionPermitidos.Contains(modelo.TipoDireccion))
            {
                ModelState.AddModelError(nameof(DireccionFormViewModel.TipoDireccion), "Selecciona un tipo válido");
            }
        }
    }
}

