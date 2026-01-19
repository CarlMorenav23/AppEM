using AppEM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Microsoft.CodeAnalysis.CSharp.Syntax;


namespace AppEM.Controllers
{
    public class Cuenta : Controller
    {
        private readonly EmpresaContext _context;

        public Cuenta(EmpresaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string usuario, string contrasena)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                ViewBag.Mensaje = "Se requiere usuario y contraseña";
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Usuario == usuario);
            if (user != null && BCrypt.Net.BCrypt.Verify(contrasena, user.Contrasena))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Usuario),
                    new Claim(ClaimTypes.Role, user.Rol),
                    new Claim("IdUsuario", user.IdUsuario.ToString())
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                if (user.Rol == "Gerente")
                {
                    return RedirectToAction("Index", "DashboardGerente");
                }
                else if (user.Rol == "Empleado")
                {
                    var empleado = await _context.Empleados.FindAsync(user.IdUsuario);
                    if (empleado != null)
                    {
                        empleado.Estatus = true;
                        await _context.SaveChangesAsync();
                    }

                    return RedirectToAction("Index", "DashboardEmpleado");
                }
                else if (user.Rol == "Admin")
                {
                    return RedirectToAction("Index", "DashboardAdmin");
                }
    
            }
            ViewBag.Mensaje = "Usuario o contraseña incorrectos";
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            if (user?.IdEmpleadoNavigation != null)
            {
                user.IdEmpleadoNavigation.Estatus = false;
                await _context.SaveChangesAsync();
            }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("LogoutConfirm");
        }

        [HttpGet]
        public IActionResult LogoutConfirm()
        {
            return View();
        }
    }
}
