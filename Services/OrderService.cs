using Microsoft.EntityFrameworkCore;
using prueba.Data;
using System;
using System.Linq;
using System.Threading.Tasks;
using prueba.Models.Pedidos;
using prueba.Models.Inventario;


namespace prueba.Services
{
    public class OrderService
    {
        private readonly ApplicationDbContext _db;
        public OrderService(ApplicationDbContext db) { _db = db; }

        // Crear orden y ajustar inventario + kardex
        public async Task<(bool Success, string Message, Orden Orden)> CreateOrderAsync(Orden orden)
        {
            using var tx = await _db.Database.BeginTransactionAsync();

            try
            {
                // Validar stock
                foreach (var det in orden.Detalles)
                {
                    var producto = await _db.Productos.FindAsync(det.ProductoId);
                    if (producto == null)
                        return (false, $"Producto {det.ProductoId} no existe", null);

                    if (producto.Stock < det.Cantidad)
                        return (false, $"Stock insuficiente para {producto.Nombre}", null);
                }

                // Calcular total
                orden.Total = orden.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

                // Guardar orden
                _db.Ordenes.Add(orden);
                await _db.SaveChangesAsync();

                // Ajustar inventario y escribir Kardex
                foreach (var det in orden.Detalles)
                {
                    var prod = await _db.Productos.FindAsync(det.ProductoId);
                    var stockAnterior = prod.Stock;
                    prod.Stock -= det.Cantidad;
                    _db.Productos.Update(prod);

                    var kardex = new Kardex
                    {
                        ProductoId = prod.Id,
                        Cantidad = det.Cantidad,
                        Tipo = "SALIDA_VENTA",
                        Fecha = DateTime.UtcNow,
                        Descripcion = $"Venta Orden #{orden.Id}",
                    };
                    _db.Kardex.Add(kardex);

                    // Alerta si cae por debajo de StockMinimo
                    if (prod.Stock <= prod.StockMinimo)
                    {
                        var alerta = new AlertasStock
                        {
                            IdProducto = prod.Id,
                            Fecha = DateTime.UtcNow,
                            Mensaje = $"Producto {prod.Nombre} llegó a stock mínimo ({prod.Stock})",
                            Estado = "Pendiente"
                        };
                        _db.Add(alerta);
                    }
                }

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                return (true, "Orden creada", orden);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return (false, ex.Message, null);
            }
        }

        // Cambiar estado con validaciones y notificaciones mínimas
        public async Task<(bool Success, string Message)> ChangeOrderStateAsync(int ordenId, EstadoPedido nuevoEstado)
        {
            var orden = await _db.Ordenes.Include(o => o.Detalles).FirstOrDefaultAsync(o => o.Id == ordenId);
            if (orden == null) return (false, "Orden no encontrada");

            // Regla simple: no permitir pasar de Entregado/Cancelado a otro
            if (orden.Estado == EstadoPedido.Entregado || orden.Estado == EstadoPedido.Cancelado)
                return (false, $"No se puede cambiar estado desde {orden.Estado}");

            // Validar transiciones (ejemplo sencillo)
            bool valido = nuevoEstado switch
            {
                EstadoPedido.Confirmado => orden.Estado == EstadoPedido.Pendiente,
                EstadoPedido.Enviado => orden.Estado == EstadoPedido.Confirmado,
                EstadoPedido.Entregado => orden.Estado == EstadoPedido.Enviado,
                EstadoPedido.Cancelado => orden.Estado == EstadoPedido.Pendiente || orden.Estado == EstadoPedido.Confirmado,
                _ => false
            };

            if (!valido) return (false, $"Transición inválida: {orden.Estado} → {nuevoEstado}");

            orden.Estado = nuevoEstado;
            await _db.SaveChangesAsync();

            // Aquí puedes crear notificaciones o logs
            return (true, "Estado actualizado");
        }
    }
}
