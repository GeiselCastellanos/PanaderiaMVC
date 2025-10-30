using System.ComponentModel.DataAnnotations;

namespace PanaderiaMVC.Models
{
    public class DetalleVenta
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public Venta Venta { get; set; } = new Venta();
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = new Producto();
        public int Cantidad { get; set; } = 0;
        public decimal Precio { get; set; } = 0;
    }
}