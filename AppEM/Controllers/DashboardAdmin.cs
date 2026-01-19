using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;
using AppEM.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace AppEM.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardAdmin : Controller
    {
        private readonly Models.EmpresaContext _context;

        public DashboardAdmin(Models.EmpresaContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var idusuario = int.Parse(s: User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdAdminNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var admin = user?.IdAdminNavigation;

            if (admin == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            return View(admin);
        }
    }
}
