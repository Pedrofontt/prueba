using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using prueba.Data;
using prueba.Models;
using prueba.Models.Productos;

namespace prueba.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductosController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ========================
        // LISTA (INDEX)
        // ========================
        public async Task<IActionResult> Index(
    string sortOrder,
    string currentFilter,
    string searchString,
    int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;

            ViewData["NombreSort"] = String.IsNullOrEmpty(sortOrder) ? "nombre_desc" : "";
            ViewData["PrecioSort"] = sortOrder == "precio_asc" ? "precio_desc" : "precio_asc";
            ViewData["StockSort"] = sortOrder == "stock_asc" ? "stock_desc" : "stock_asc";

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            var productos = _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Marca)
                .Include(p => p.Proveedor)
                .AsQueryable();

            // === FILTRO GENERAL POR NOMBRE ===
            if (!String.IsNullOrEmpty(searchString))
            {
                productos = productos.Where(p =>
                    p.Nombre.Contains(searchString) ||
                    (p.Categoria != null && p.Categoria.Nombre.Contains(searchString)) ||
                    (p.Marca != null && p.Marca.Nombre.Contains(searchString))
                );
            }

            // === ORDENAMIENTO ===
            switch (sortOrder)
            {
                case "nombre_desc":
                    productos = productos.OrderByDescending(p => p.Nombre);
                    break;

                case "precio_asc":
                    productos = productos.OrderBy(p => p.Precio);
                    break;

                case "precio_desc":
                    productos = productos.OrderByDescending(p => p.Precio);
                    break;

                case "stock_asc":
                    productos = productos.OrderBy(p => p.Stock);
                    break;

                case "stock_desc":
                    productos = productos.OrderByDescending(p => p.Stock);
                    break;

                default:
                    productos = productos.OrderBy(p => p.Nombre);
                    break;
            }

            int pageSize = 10;
            return View(await PaginatedList<Producto>.CreateAsync(
                productos.AsNoTracking(),
                pageNumber ?? 1,
                pageSize
            ));
        }



        // ========================
        // DETALLES
        // ========================
        public async Task<IActionResult> Detalles(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Marca)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // ========================
        // CREAR — GET
        // ========================
        public IActionResult Crear()
        {
            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nombre");
            ViewBag.Marcas = new SelectList(_context.Marcas, "Id", "Nombre");
            ViewBag.Proveedores = new SelectList(_context.Proveedores, "Id", "Nombre");

            return View();
        }

        // ========================
        // CREAR — POST
        // ========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Producto producto, IFormFile? imagenFile)
        {
            // --- Validación de modelo ---
            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nombre");
                ViewBag.Marcas = new SelectList(_context.Marcas, "Id", "Nombre");
                ViewBag.Proveedores = new SelectList(_context.Proveedores, "Id", "Nombre");
                return View(producto);
            }

            // --- SKU AUTOGENERADO ---
            if (string.IsNullOrEmpty(producto.SKU))
                producto.SKU = Guid.NewGuid().ToString("N")[..8].ToUpper();

            // --- MANEJO DE IMAGEN ---
            if (imagenFile != null && imagenFile.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "img", "productos");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = $"{Guid.NewGuid()}{Path.GetExtension(imagenFile.FileName)}";
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imagenFile.CopyToAsync(stream);
                }

                producto.Imagen = "/img/productos/" + fileName;
            }
            else
            {
                producto.Imagen = "/img/productos/default.png";   // default asegurado
            }

            // --- VALORES DEFAULTS PARA EVITAR CRASHES ---
            producto.Stock = producto.Stock < 0 ? 0 : producto.Stock;
            producto.StockMinimo = producto.StockMinimo < 0 ? 0 : producto.StockMinimo;
            producto.Precio = producto.Precio < 0 ? 0 : producto.Precio;

            // --- LLAVES FORÁNEAS OPCIONALES ---
            // Si el user no seleccionó nada, se guarda NULL sin romper EF.
            if (producto.CategoriaId == 0) producto.CategoriaId = null;
            if (producto.MarcaId == 0) producto.MarcaId = null;
            if (producto.ProveedorId == 0) producto.ProveedorId = null;

            // --- GUARDAR ---
            _context.Add(producto);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // ========================
        // EDITAR — GET
        // ========================
        public async Task<IActionResult> Editar(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound();

            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nombre", producto.CategoriaId);
            ViewBag.Marcas = new SelectList(_context.Marcas, "Id", "Nombre", producto.MarcaId);
            ViewBag.Proveedores = new SelectList(_context.Proveedores, "Id", "Nombre", producto.ProveedorId);

            return View(producto);
        }

        // ========================
        // EDITAR — POST
        // ========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Producto producto, IFormFile? imagenFile)
        {
            var dbProducto = await _context.Productos.FindAsync(id);

            if (dbProducto == null)
                return NotFound();

            // Actualizar propiedades
            dbProducto.Nombre = producto.Nombre;
            dbProducto.Descripcion = producto.Descripcion;
            dbProducto.Precio = Math.Max(producto.Precio, 0);
            dbProducto.Stock = Math.Max(producto.Stock, 0);
            producto.StockMinimo = Math.Max(producto.StockMinimo ?? 0, 0);
            dbProducto.CategoriaId = producto.CategoriaId == 0 ? null : producto.CategoriaId;
            dbProducto.MarcaId = producto.MarcaId == 0 ? null : producto.MarcaId;
            dbProducto.ProveedorId = producto.ProveedorId == 0 ? null : producto.ProveedorId;

            // Imagen nueva
            if (imagenFile != null)
            {
                await EliminarImagen(dbProducto.Imagen);
                dbProducto.Imagen = await GuardarImagen(imagenFile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ========================
        // ELIMINAR — GET
        // ========================
        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Marca)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // ========================
        // ELIMINAR — POST
        // ========================
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
                return NotFound();

            await EliminarImagen(producto.Imagen);

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ========================
        // MÉTODOS AUXILIARES
        // ========================

        private string GenerarSKU()
        {
            var ultimo = _context.Productos
                .OrderByDescending(p => p.Id)
                .FirstOrDefault();

            int numero = 1;

            if (ultimo != null && !string.IsNullOrEmpty(ultimo.SKU))
            {
                var partes = ultimo.SKU.Split('-');
                if (partes.Length == 2 && int.TryParse(partes[1], out int n))
                    numero = n + 1;
            }

            return $"SKU-{numero:D4}";
        }

        private async Task<string> GuardarImagen(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return "/img/productos/default.jpg";

            string[] permitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            string ext = Path.GetExtension(file.FileName).ToLower();

            if (!permitidas.Contains(ext))
                return "/img/productos/default.jpg";

            string folder = Path.Combine(_env.WebRootPath, "img", "productos");
            Directory.CreateDirectory(folder); // garantiza estructura completa

            string fileName = $"{Guid.NewGuid()}{ext}";
            string path = Path.Combine(folder, fileName);

            try
            {
                using var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
                await file.CopyToAsync(stream);
            }
            catch
            {
                return "/img/productos/default.jpg";
            }

            return "/img/productos/" + fileName;
        }

        private async Task EliminarImagen(string? ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || ruta.Contains("default"))
                return;

            string fullPath = Path.Combine(_env.WebRootPath, ruta.TrimStart('/'));

            if (System.IO.File.Exists(fullPath))
            {
                try
                {
                    System.IO.File.Delete(fullPath);
                }
                catch
                {
                    // Ignorar errores (archivo bloqueado, permisos, etc.)
                }
            }
        }
    }
}
