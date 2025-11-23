using System.ComponentModel.DataAnnotations.Schema;

namespace prueba.Models
{
    public class ProductoCategoria
    {
        public int ProductoId { get; set; }
        public Producto Producto { get; set; }

        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }
    }
}
