using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using grisazul.Data;
using grisazul.Models;
using grisazul.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace grisazul.Controllers
{
    [RequireRole("Administrador")]
    public class CategoriaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTAR
        public async Task<IActionResult> Index()
        {
            var categorias = await _context.Categorias
                .Include(c => c.CategoriaPadre)
                .ToListAsync();
            return View(categorias);
        }

        // DETALLES
        public async Task<IActionResult> Details(int id)
        {
            var categoria = await _context.Categorias
                .Include(c => c.CategoriaPadre)
                .Include(c => c.Productos!)
                    .ThenInclude(p => p.Admin)
                .FirstOrDefaultAsync(c => c.IdCategoria == id);

            if (categoria == null) return NotFound();
            return View(categoria);
        }

        // CREAR - GET
        public IActionResult Create()
        {
            ViewBag.Categorias = new SelectList(_context.Categorias, "IdCategoria", "Nombre");
            return View();
        }

        // CREAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                _context.Add(categoria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categorias = new SelectList(_context.Categorias, "IdCategoria", "Nombre", categoria.IdCategoriaPadre);
            return View(categoria);
        }

        // EDITAR - GET
        public async Task<IActionResult> Edit(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null) return NotFound();

            var categoriasDisponibles = await _context.Categorias
                .Where(c => c.IdCategoria != id)
                .ToListAsync();
            ViewBag.Categorias = new SelectList(categoriasDisponibles, "IdCategoria", "Nombre", categoria.IdCategoriaPadre);
            return View(categoria);
        }

        // EDITAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Categoria categoria)
        {
            if (id != categoria.IdCategoria) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Categorias.Any(c => c.IdCategoria == id))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var categoriasDisponibles = await _context.Categorias
                .Where(c => c.IdCategoria != id)
                .ToListAsync();
            ViewBag.Categorias = new SelectList(categoriasDisponibles, "IdCategoria", "Nombre", categoria.IdCategoriaPadre);
            return View(categoria);
        }

        // ELIMINAR - GET
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _context.Categorias
                .Include(c => c.CategoriaPadre)
                .FirstOrDefaultAsync(c => c.IdCategoria == id);

            if (categoria == null) return NotFound();
            return View(categoria);
        }

        // ELIMINAR - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria != null)
            {
                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
