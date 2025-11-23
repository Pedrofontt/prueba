using System;
namespace prueba.Models.Pedidos

{
    public class Pago
    {
        public int Id { get; set; }

        public int OrdenId { get; set; }
        public Orden Orden { get; set; }

        public decimal Monto { get; set; }

        public string Metodo { get; set; } // Stripe, PayPal, etc.
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
