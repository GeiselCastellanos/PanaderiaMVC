using Microsoft.AspNetCore.Mvc;
using PanaderiaMVC.Data;
using PanaderiaMVC.Models;

namespace PanaderiaMVC.Controllers
{
    public class CuentaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CuentaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Usuario usuario)
        {
            var user = _context.Usuarios
                .FirstOrDefault(u => u.Email == usuario.Email && u.Password == usuario.Password);

            if (user != null)
            {
                HttpContext.Session.SetString("UsuarioId", user.Id.ToString());
                HttpContext.Session.SetString("Rol", user.Rol);

                if (user.Rol == "Admin")
                    return RedirectToAction("Index", "Producto");
                else
                    return RedirectToAction("NuevaVenta", "Venta");
            }

            ViewBag.Error = "Credenciales incorrectas";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}