using System.Collections.Generic;

namespace prueba.Models.Productos
{
    public class ProductFilterViewModel
    {
        public string? Nombre { get; set; }
        public int? CategoriaId { get; set; }
        public int? MarcaId { get; set; }
        public decimal? PrecioMin { get; set; }
        public decimal? PrecioMax { get; set; }
        public bool? Disponible { get; set; } // true = stock>0, false = stock=0

        public List<Producto> Productos { get; set; } = new();
    }
}
