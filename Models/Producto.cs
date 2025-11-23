using prueba.Models;
using System.ComponentModel.DataAnnotations;

namespace prueba.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string? Nombre { get; set; }

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        public string? SKU { get; set; }
        public decimal Precio { get; set; }

        public int Stock { get; set; }
        public int? StockMinimo { get; set; }
        public string? Imagen { get; set; }

        public int? CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public int? MarcaId { get; set; }
        public Marca? Marca { get; set; }

        public int? ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }

        public List<ProductoCategoria> ProductoCategorias { get; set; } = new();
    }
}
