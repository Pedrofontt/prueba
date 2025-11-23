using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace prueba.Models.Pedidos
{
    public class Orden
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

        public decimal Total { get; set; }

        public List<OrdenDetalle> Detalles { get; set; } = new();
    }
}

