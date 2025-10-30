using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PanaderiaMVC.Models
{
    public class Venta
    {
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "El total debe ser positivo.")]
        public decimal Total { get; set; } = 0;

        [Required]
        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}