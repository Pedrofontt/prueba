using System;

namespace prueba.Models.Inventario
{
    public class AlertasStock
    {
        public int Id { get; set; }

        public int IdProducto { get; set; }
        public Producto Producto { get; set; }

        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; }

        public string Estado { get; set; } // "Pendiente", "Revisado"
    }
}
