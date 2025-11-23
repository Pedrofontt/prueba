using System;

namespace prueba.Models.Inventario
{
    public class Kardex
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }
        public Producto Producto { get; set; }

        public int Cantidad { get; set; }

        public string Tipo { get; set; }  // EJ: "SALIDA_VENTA"
        public DateTime Fecha { get; set; }

        public string Descripcion { get; set; }
    }
}
