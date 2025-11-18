using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using grisazul.Data;
using grisazul.Filters;
using grisazul.Models;

namespace grisazul.Controllers
{
    [RequireRole("Administrador")]
    public class MetodoPagoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MetodoPagoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.MetodosPago.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m => m.Nombre.ToLower().Contains(search.ToLower()));
            }

            var metodos = await query
                .OrderBy(m => m.Nombre)
                .ToListAsync();

            ViewBag.Search = search;
            return View(metodos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new MetodoPago());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MetodoPago metodoPago)
        {
            if (await _context.MetodosPago.AnyAsync(m => m.Nombre == metodoPago.Nombre))
            {
                ModelState.AddModelError(nameof(MetodoPago.Nombre), "Ya existe un método con este nombre.");
            }

            if (!ModelState.IsValid)
            {
                return View(metodoPago);
            }

            _context.MetodosPago.Add(metodoPago);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Método de pago creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var metodoPago = await _context.MetodosPago.FindAsync(id);
            if (metodoPago == null)
            {
                return NotFound();
            }

            return View(metodoPago);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MetodoPago metodoPago)
        {
            if (id != metodoPago.IdMetodo)
            {
                return BadRequest();
            }

            if (await _context.MetodosPago.AnyAsync(m => m.IdMetodo != id && m.Nombre == metodoPago.Nombre))
            {
                ModelState.AddModelError(nameof(MetodoPago.Nombre), "Ya existe un método con este nombre.");
            }

            if (!ModelState.IsValid)
            {
                return View(metodoPago);
            }

            _context.MetodosPago.Update(metodoPago);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Método de pago actualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var metodoPago = await _context.MetodosPago.FindAsync(id);
            if (metodoPago == null)
            {
                return NotFound();
            }

            return View(metodoPago);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var metodoPago = await _context.MetodosPago.FindAsync(id);
            if (metodoPago == null)
            {
                return NotFound();
            }

            var tienePedidos = await _context.Pedidos.AnyAsync(p => p.IdMetodo == id);
            if (tienePedidos)
            {
                TempData["Error"] = "No se puede eliminar este método porque está asociado a pedidos.";
                return RedirectToAction(nameof(Index));
            }

            _context.MetodosPago.Remove(metodoPago);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Método de pago eliminado.";
            return RedirectToAction(nameof(Index));
        }
    }
}
