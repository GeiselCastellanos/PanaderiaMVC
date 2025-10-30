using Microsoft.AspNetCore.Mvc;
using PanaderiaMVC.Data;
using PanaderiaMVC.Models;

namespace PanaderiaMVC.Controllers
{
    public class VentaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Nueva()
        {
            ViewBag.Productos = _context.Productos.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Nueva(List<int> productoIds, List<int> cantidades)
        {
            var venta = new Venta();
            decimal total = 0;

            for (int i = 0; i < productoIds.Count; i++)
            {
                var producto = _context.Productos.Find(productoIds[i]);
                if (producto != null)
                {
                    var detalle = new DetalleVenta
                    {
                        ProductoId = producto.Id,
                        Cantidad = cantidades[i],
                        Precio = producto.Precio,
                        Producto = producto
                    };

                    venta.Detalles.Add(detalle);
                    total += producto.Precio * cantidades[i];

                    producto.Stock -= cantidades[i];
                    _context.Productos.Update(producto);
                }
            }

            venta.Total = total;
            venta.Fecha = DateTime.Now;
            venta.UsuarioId = 1; // ← Aquí puedes usar el ID del usuario logueado

            _context.Ventas.Add(venta);
            _context.SaveChanges();

            return RedirectToAction("Historial");
        }

        public IActionResult Historial()
        {
            var ventas = _context.Ventas
                .Select(v => new
                {
                    v.Id,
                    v.Fecha,
                    v.Total,
                    Detalles = v.Detalles.Select(d => new {
                        d.Producto.Nombre,
                        d.Cantidad,
                        d.Precio
                    })
                }).ToList();

            return View(ventas);
        }
    }
}