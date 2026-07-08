using CeplanTest.Data;
using CeplanTest.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CeplanTest.Controllers
{
    public class AccountController : Controller
    {
        private const int MaxIntentosFallidos = 5;
        private static readonly TimeSpan TiempoBloqueo = TimeSpan.FromMinutes(15);

        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(bool expired = false)
        {
            ViewData["SessionExpired"] = expired;
            return View(new LoginViewModel());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == model.NombreUsuario
                                        && u.TipoDocumento == model.TipoDocumento);

            if (usuario == null || !usuario.Activo)
            {
                ModelState.AddModelError(nameof(model.NombreUsuario), "Usuario incorrecto");
                return View(model);
            }

            // Cuenta bloqueada temporalmente por exceso de intentos fallidos (CVF)
            if (usuario.BloqueadoHasta.HasValue && usuario.BloqueadoHasta.Value > DateTime.UtcNow)
            {
                ViewData["CuentaBloqueada"] = true;
                return View(model);
            }

            bool passwordValida = PasswordHelper.VerifyPassword(model.Password, usuario.PasswordHash);

            if (!passwordValida)
            {
                usuario.IntentosFallidos++;

                if (usuario.IntentosFallidos >= MaxIntentosFallidos)
                {
                    usuario.BloqueadoHasta = DateTime.UtcNow.Add(TiempoBloqueo);
                    await _context.SaveChangesAsync();
                    ViewData["CuentaBloqueada"] = true;
                    return View(model);
                }

                await _context.SaveChangesAsync();
                ModelState.AddModelError(nameof(model.Password), "Contraseña incorrecta");
                return View(model);
            }

            // Credenciales correctas: reseteamos el contador de intentos fallidos
            usuario.IntentosFallidos = 0;
            usuario.BloqueadoHasta = null;
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim("NombreCompleto", usuario.NombreCompleto),
                new Claim("Cargo", usuario.Cargo ?? string.Empty),
                new Claim("Dependencia", usuario.Dependencia ?? string.Empty),
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Usuarios");
        }

        // GET: /Account/Logout
        // Cierre de sesión manual (botón "Salir"): no muestra el aviso de sesión expirada.
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // GET: /Account/LogoutPorInactividad
        // Cierre de sesión automático disparado por el contador de inactividad (site.js): sí muestra el aviso.
        [Authorize]
        public async Task<IActionResult> LogoutPorInactividad()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", new { expired = true });
        }

        // POST: /Account/ExtendSession
        // Cualquier petición autenticada renueva la cookie deslizante (SlidingExpiration).
        // Este endpoint solo le da al cliente una respuesta explícita para el botón "Extender sesión".
        [Authorize]
        [HttpPost]
        public IActionResult ExtendSession()
        {
            return Ok();
        }

        // GET: /Account/Activacion
        // Pantalla estática de "cuenta activada" (según flujo del Figma).
        [HttpGet]
        public IActionResult Activacion()
        {
            return View();
        }
    }
}
