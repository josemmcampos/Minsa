using Microsoft.AspNetCore.Mvc;
using Minsa.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace Minsa.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 👇 SOLO UN INDEX (GET)
        public IActionResult Index()
        {
            HttpContext.Session.Clear(); // 👈 LIMPIA TODO
            return View();
        }

        [HttpPost]
        public IActionResult Index(string usuario, string password)
        {
            var user = _context.Usuarios
                .FirstOrDefault(u => u.Usuarios == usuario && u.Password == password);

            if (user != null)
            {
                // 👇 GUARDAR SESIÓN
                HttpContext.Session.SetString("Usuario", user.Usuarios);

                return RedirectToAction("Dashboard", "Home");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View();
        }
    }
}