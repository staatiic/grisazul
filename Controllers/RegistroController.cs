using Microsoft.AspNetCore.Mvc;
using grisazul.Data;
using grisazul.Models;

namespace grisazul.Controllers
{
    public class RegistroController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistroController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Usuario nuevoUsuario)
        {
            if (ModelState.IsValid)
            {
                nuevoUsuario.Estado = true; // activo por defecto
                nuevoUsuario.Rol ??= "Cliente"; // si no se especifica

                _context.Usuarios.Add(nuevoUsuario);
                _context.SaveChanges();

                TempData["Mensaje"] = "Usuario registrado correctamente.";
                return RedirectToAction("Index", "Login");
            }

            return View(nuevoUsuario);
        }
    }
}
