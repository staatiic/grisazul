using System;
using Microsoft.AspNetCore.Mvc;
using grisazul.Models;
using grisazul.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace grisazul.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public UsuarioController(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        // ===================== LOGIN =====================
        [HttpGet]
        public IActionResult Login()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId != null)
            {
                var rolActual = HttpContext.Session.GetString("UsuarioRol");
                if (string.Equals(rolActual, "Administrador", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Categoria");
                }

                return RedirectToAction("Index", "Perfil");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Usuario usuario)
        {
            if (usuario == null || string.IsNullOrEmpty(usuario.Correo) || string.IsNullOrEmpty(usuario.Contraseña))
            {
                TempData["Mensaje"] = "Por favor, completa todos los campos";
                return View();
            }

            var usuarioDb = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == usuario.Correo && u.Estado);

            if (usuarioDb != null)
            {
                PasswordVerificationResult resultadoVerificacion;
                try
                {
                    resultadoVerificacion = _passwordHasher.VerifyHashedPassword(usuarioDb, usuarioDb.Contraseña, usuario.Contraseña);
                }
                catch (FormatException)
                {
                    if (usuarioDb.Contraseña == usuario.Contraseña)
                    {
                        usuarioDb.Contraseña = _passwordHasher.HashPassword(usuarioDb, usuario.Contraseña);
                        await _context.SaveChangesAsync();
                        resultadoVerificacion = PasswordVerificationResult.Success;
                    }
                    else
                    {
                        TempData["Mensaje"] = "Correo o contraseña incorrectos";
                        return View();
                    }
                }

                if (resultadoVerificacion == PasswordVerificationResult.Failed)
                {
                    if (usuarioDb.Contraseña == usuario.Contraseña)
                    {
                        usuarioDb.Contraseña = _passwordHasher.HashPassword(usuarioDb, usuario.Contraseña);
                        await _context.SaveChangesAsync();
                        resultadoVerificacion = PasswordVerificationResult.Success;
                    }
                    else
                    {
                        TempData["Mensaje"] = "Correo o contraseña incorrectos";
                        return View();
                    }
                }
                else if (resultadoVerificacion == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    usuarioDb.Contraseña = _passwordHasher.HashPassword(usuarioDb, usuario.Contraseña);
                    await _context.SaveChangesAsync();
                }

                HttpContext.Session.SetInt32("UsuarioId", usuarioDb.Id_Usuario);
                HttpContext.Session.SetString("UsuarioNombre", usuarioDb.Nombre);
                HttpContext.Session.SetString("UsuarioRol", usuarioDb.Rol);

                if (usuarioDb.Rol == "Administrador")
                {
                    return RedirectToAction("Index", "Categoria");
                }

                return RedirectToAction("Index", "Perfil");
            }

            TempData["Mensaje"] = "Correo o contraseña incorrectos";
            return View();
        }

        // ===================== REGISTRO =====================
        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(Usuario usuario)
        {
            ModelState.Remove(nameof(Usuario.Rol));
            usuario.Rol = "Cliente";
            usuario.Estado = true;

            if (ModelState.IsValid)
            {
                // Opcional: Validar que el correo no exista
                var existeCorreo = _context.Usuarios.Any(u => u.Correo == usuario.Correo);
                if (existeCorreo)
                {
                    TempData["Mensaje"] = "Este correo ya está registrado";
                    return View(usuario);
                }

                // Guardar usuario en la DB
                usuario.Contraseña = _passwordHasher.HashPassword(usuario, usuario.Contraseña);
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "Registro exitoso, ya puedes iniciar sesión";
                return RedirectToAction("Login");
            }

            return View(usuario);
        }

        // ===================== LOGOUT (opcional) =====================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
