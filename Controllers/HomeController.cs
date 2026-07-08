using System.Diagnostics;
using CeplanTest.Models;
using Microsoft.AspNetCore.Mvc;

namespace CeplanTest.Controllers
{
    // Controlador mínimo requerido por el manejador de excepciones global (ver Program.cs:
    // app.UseExceptionHandler("/Home/Error")), que solo se activa fuera de Development.
    public class HomeController : Controller
    {
        [Route("/Home/Error")]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
