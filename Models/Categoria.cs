using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace prueba.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Nombre { get; set; }

        public int? ParentId { get; set; }
        public Categoria Parent { get; set; }

        public ICollection<Categoria> Subcategorias { get; set; }
        public List<ProductoCategoria> ProductoCategorias { get; set; } = new();

    }

}
