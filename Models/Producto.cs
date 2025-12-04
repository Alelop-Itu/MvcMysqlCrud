using System.ComponentModel.DataAnnotations;

namespace MvcMysqlCrud.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public required string Nombre { get; set; } // <-- 'required' agregado

        [Required]
        public decimal Precio { get; set; }
        
        public string? Descripcion { get; set; }
    }
}