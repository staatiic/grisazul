using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using grisazul.Data;
using grisazul.Filters;
using grisazul.Models;
using grisazul.Models.ViewModels;

namespace grisazul.Controllers
{
    [RequireRole("Administrador")]
    public class AdminUsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public AdminUsuariosController(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        public async Task<IActionResult> Index(string? search)
        {
            var usuariosQuery = _context.Usuarios.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                usuariosQuery = usuariosQuery.Where(u =>
                    u.Nombre.ToLower().Contains(search.ToLower()) ||
                    u.Apellido.ToLower().Contains(search.ToLower()) ||
                    u.Correo.ToLower().Contains(search.ToLower()));
            }

            var usuarios = await usuariosQuery
                .OrderBy(u => u.Rol)
                .ThenBy(u => u.Nombre)
                .ThenBy(u => u.Apellido)
                .ToListAsync();

            ViewBag.Search = search;
            return View(usuarios);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new UsuarioAdminFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UsuarioAdminFormViewModel modelo)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Correo == modelo.Correo))
            {
                ModelState.AddModelError(nameof(modelo.Correo), "Este correo ya está registrado.");
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var nuevoUsuario = new Usuario
            {
                Nombre = modelo.Nombre,
                Apellido = modelo.Apellido,
                Correo = modelo.Correo,
                Telefono = modelo.Telefono,
                Rol = modelo.Rol,
                Estado = modelo.Estado
            };

            nuevoUsuario.Contraseña = _passwordHasher.HashPassword(nuevoUsuario, modelo.Password!);

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Usuario creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            var modelo = new UsuarioAdminFormViewModel
            {
                IdUsuario = usuario.Id_Usuario,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Correo = usuario.Correo,
                Telefono = usuario.Telefono,
                Rol = usuario.Rol,
                Estado = usuario.Estado
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UsuarioAdminFormViewModel modelo)
        {
            if (id != modelo.IdUsuario)
            {
                return BadRequest();
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            var correoDuplicado = await _context.Usuarios
                .AnyAsync(u => u.Id_Usuario != id && u.Correo == modelo.Correo);
            if (correoDuplicado)
            {
                ModelState.AddModelError(nameof(modelo.Correo), "Otro usuario ya utiliza este correo.");
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            usuario.Nombre = modelo.Nombre;
            usuario.Apellido = modelo.Apellido;
            usuario.Correo = modelo.Correo;
            usuario.Telefono = modelo.Telefono;
            usuario.Rol = modelo.Rol;
            usuario.Estado = modelo.Estado;

            if (!string.IsNullOrWhiteSpace(modelo.Password))
            {
                usuario.Contraseña = _passwordHasher.HashPassword(usuario, modelo.Password);
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Usuario actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            var usuarioActualId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioActualId.HasValue && usuario.Id_Usuario == usuarioActualId.Value)
            {
                TempData["Error"] = "No puedes eliminar tu propio usuario.";
                return RedirectToAction(nameof(Index));
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Usuario eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}

