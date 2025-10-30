using System.ComponentModel.DataAnnotations;

namespace PanaderiaMVC.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; } = 0;
        public int Stock { get; set; } = 0;
        public string Categoria { get; set; } = string.Empty;
    }
}