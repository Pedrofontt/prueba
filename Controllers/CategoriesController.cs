using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prueba.Data;
using prueba.Models;

namespace prueba.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // INDEX: muestra las categorias raíz (ParentId == null)
        // además tratamos registros "rotos" (ParentId == Id) como si fueran null.
        public async Task<IActionResult> Index()
        {
            // Opcional: corregir auto-referencias en memoria (no persistimos aquí)
            var todas = await _context.Categorias
                .Include(c => c.Subcategorias)
                .ToListAsync();

            // Arreglar en memoria para la vista: si ParentId == Id, tratar como raíz
            foreach (var c in todas)
            {
                if (c.ParentId.HasValue && c.ParentId.Value == c.Id)
                {
                    c.ParentId = null;
                }
            }

            // Seleccionar solo raíces después de la corrección en memoria
            var raices = todas.Where(c => c.ParentId == null).ToList();

            return View(raices);
        }

        // GET: Crear
        public IActionResult Crear()
        {
            ViewBag.CategoriasPadre = _context.Categorias.ToList();
            return View();
        }

        // POST: Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Categoria categoria)
        {
            // Validación simple: evitar que ParentId apunte a sí mismo
            if (categoria.ParentId.HasValue && categoria.ParentId.Value == categoria.Id)
            {
                ModelState.AddModelError("ParentId", "La categoría no puede ser su propia padre.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CategoriasPadre = _context.Categorias.ToList();
                return View(categoria);
            }

            // Si ParentId == 0 o negative => null
            if (categoria.ParentId.HasValue && categoria.ParentId.Value <= 0)
                categoria.ParentId = null;

            _context.Add(categoria);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Editar
        public async Task<IActionResult> Editar(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null) return NotFound();

            ViewBag.CategoriasPadre = _context.Categorias
                .Where(c => c.Id != id) // no mostrar la categoría misma como padre posible
                .ToList();

            return View(categoria);
        }

        // POST: Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Categoria categoria)
        {
            if (id != categoria.Id) return NotFound();

            if (categoria.ParentId.HasValue && categoria.ParentId.Value == categoria.Id)
            {
                ModelState.AddModelError("ParentId", "La categoría no puede ser su propia padre.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CategoriasPadre = _context.Categorias
                    .Where(c => c.Id != id)
                    .ToList();
                return View(categoria);
            }

            // Normalizar ParentId
            if (categoria.ParentId.HasValue && categoria.ParentId.Value <= 0)
                categoria.ParentId = null;

            _context.Update(categoria);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Eliminar
        public async Task<IActionResult> Eliminar(int id)
        {
            var categoria = await _context.Categorias
                .Include(c => c.Subcategorias)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null) return NotFound();

            return View(categoria);
        }

        // POST: Eliminar confirmado
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null) return NotFound();

            // Remover subcategorías (si quieres conservarlas, adaptar esta lógica)
            var subs = _context.Categorias.Where(c => c.ParentId == id);
            _context.Categorias.RemoveRange(subs);

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ---------- UTIL (opcional) ----------
        // Acción que corrige en la BD filas donde ParentId == Id (auto-referencias).
        // Úsala una vez si quieres limpiar la tabla manualmente.
        [HttpPost]
        public async Task<IActionResult> CorregirAutoReferencias()
        {
            var malos = await _context.Categorias
                .Where(c => c.ParentId != null && c.ParentId == c.Id)
                .ToListAsync();

            if (!malos.Any())
                return Content("No se encontraron auto-referencias.");

            foreach (var m in malos)
            {
                m.ParentId = null;
                _context.Update(m);
            }

            await _context.SaveChangesAsync();
            return Content($"Se corrigieron {malos.Count} registros.");
        }
    }
}
