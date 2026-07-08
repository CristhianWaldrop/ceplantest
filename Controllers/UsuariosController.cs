using CeplanTest.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CeplanTest.Controllers
{
    [Authorize] // Requiere haber iniciado sesión (cookie de autenticación)
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Usuarios
        // Perfil del usuario actualmente autenticado (según el flujo "Gestión de usuarios" del Figma).
        public async Task<IActionResult> Index()
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == User.Identity!.Name);

            if (usuario == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewData["NombreCompletoActual"] = usuario.NombreCompleto;
            ViewData["CargoActual"] = usuario.Cargo;

            return View(usuario);
        }
    }
}
