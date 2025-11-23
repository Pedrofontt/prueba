using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using prueba.Data;
using prueba.Models;
using prueba.Models.Pedidos;
using prueba.Services;
namespace prueba.Controllers.Admin

{
    [Authorize(Roles = "Admin")]
    public class OrdenesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly OrderService _orderService;

        public OrdenesController(ApplicationDbContext db, OrderService orderService)
        {
            _db = db;
            _orderService = orderService;
        }

        // GET: Admin/Ordenes
        public async Task<IActionResult> Index()
        {
            var ordenes = await _db.Ordenes
                .Include(o => o.Cliente)
                .OrderByDescending(o => o.Fecha)
                .ToListAsync();

            return View(ordenes);
        }

        // GET: Admin/Ordenes/Detalles/5
        public async Task<IActionResult> Detalles(int id)
        {
            var orden = await _db.Ordenes
                .Include(o => o.Cliente)
                .Include(o => o.Detalles).ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (orden == null) return NotFound();
            return View(orden);
        }

        // POST: Admin/Ordenes/CambiarEstado
        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id, EstadoPedido nuevoEstado)
        {
            var (success, message) = await _orderService.ChangeOrderStateAsync(id, nuevoEstado);
            if (!success) TempData["Error"] = message;
            else TempData["Success"] = message;
            return RedirectToAction("Detalles", new { id });
        }

        // (Opcional) Acción para crear orden manualmente (Admin)
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            ViewBag.Productos = await _db.Productos.Where(p => p.Stock > 0).ToListAsync();
            ViewBag.Clientes = await _db.Clientes.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromForm] Orden orden)
        {
            // aquí podrías recibir estados y detalles desde el formulario,
            // o recibir un JSON. Para simplicidad: usaré OrderService
            var (success, message, created) = await _orderService.CreateOrderAsync(orden);
            if (!success) TempData["Error"] = message;
            else TempData["Success"] = "Orden creada: " + created.Id;
            return RedirectToAction("Index");
        }
    }
}

