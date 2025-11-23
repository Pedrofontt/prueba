namespace prueba.Models.Pedidos
{
    public enum EstadoPedido
    {
        Pendiente,   // pedido creado, no pagado/ no procesado
        Confirmado,  // pago confirmado / listo para preparar
        Enviado,     // salió del almacén
        Entregado,   // recibido por cliente
        Cancelado    // anulado
    }
}
