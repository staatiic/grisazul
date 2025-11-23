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
        public async Task<IActionResult> Create(Categoria categoria)
        {
            // Validar duplicado (mismo nombre)
            bool nombreDuplicado = await _context.Categorias
                .AnyAsync(c => c.Nombre.ToLower() == categoria.Nombre.ToLower());

            if (nombreDuplicado)
            {
                ModelState.AddModelError("Nombre", "Ya existe una categoria con este nombre.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(categoria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Volvemos a cargar la lista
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
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }

            // Verificar si tiene categorías hijas
            var categoriasHijas = await _context.Categorias
                .Where(c => c.IdCategoriaPadre == id)
                .ToListAsync();

            if (categoriasHijas.Any())
            {
                var nombresHijos = string.Join(", ", categoriasHijas.Select(c => c.Nombre));
                TempData["Error"] = $"No se puede eliminar la categoria {categoria.Nombre} porque tiene {categoriasHijas.Count} categoria(s) hija(s) asociada(s): {nombresHijos}. Por favor, elimina o reasigna primero las categorias hijas.";
                return RedirectToAction(nameof(Index));
            }

            // Verificar si tiene productos asociados
            var productosAsociados = await _context.Productos
                .Where(p => p.IdCategoria == id)
                .ToListAsync();

            if (productosAsociados.Any())
            {
                var cantidadProductos = productosAsociados.Count;
                var nombresProductos = string.Join(", ", productosAsociados.Take(5).Select(p => p.Nombre));
                var mensajeAdicional = cantidadProductos > 5 ? $" y {cantidadProductos - 5} más" : "";
                TempData["Error"] = $"No se puede eliminar la categoria {categoria.Nombre} porque tiene {cantidadProductos} producto(s) asociado(s): {nombresProductos}{mensajeAdicional}. Por favor, reasigna o elimina primero los productos de esta categoria.";
                return RedirectToAction(nameof(Index));
            }

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Categoria eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
