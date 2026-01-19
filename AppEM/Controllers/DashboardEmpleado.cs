using AppEM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppEM.Controllers
{
    [Authorize(Roles = "Empleado")]
    public class DashboardEmpleado : Controller
    {
        private readonly EmpresaContext _context;

        public DashboardEmpleado(EmpresaContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var idusuario = int.Parse(s: User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdEmpleadoNavigation)
                    .ThenInclude(e => e.IdPuestoNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var empleado = user?.IdEmpleadoNavigation;

            if (empleado == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            return View(empleado);
        }

        public async Task<IActionResult> ListaActividades()
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var empleado = user?.IdEmpleadoNavigation;

            if (empleado == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var actividadList = await _context.Actividades
                .Where(a => a.IdEmpleado == empleado.IdEmpleado)
                .ToListAsync();
            return View(actividadList);
        }

        [HttpGet]
        public async Task<IActionResult> RealizarActividad(int idActividad)
        {
            var actividad = await _context.Actividades
                .Include(a => a.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(a => a.IdActivity == idActividad);

            if (actividad == null)
            {
                return NotFound();
            }

            return View(actividad);
        }

        [HttpPost]
        public async Task<IActionResult> RealizarActividad(int idActividad, string evidencia)
        {
            var actividad = await _context.Actividades.FindAsync(idActividad);

            if (actividad == null)
            {
                return NotFound();
            }

            if (actividad.Estado == 0 && actividad.FechaLimite < DateOnly.FromDateTime(DateTime.Today))
            {
                TempData["Mensaje"] = "La actividad ya ha sido completada o la fecha limite ha pasado.";
                return RedirectToAction("ListaActividades");
            }

            // Aquí se puede guardar la evidencia en la base de datos
            actividad.Evidencia = evidencia; // Asignar la evidencia a la actividad
            actividad.Estado = 2;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Actividad completada";
            return RedirectToAction("ListaActividades");
        }

        [HttpGet]
        public ActionResult Descanso()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> guardarDescanso(string tiempoDescanso)
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var empleado = user?.IdEmpleadoNavigation;

            if (empleado != null)
            {
                Console.WriteLine($"Empleado: {empleado.Nombre} {empleado.ApPaterno} {empleado.ApMaterno}, descanso de: {tiempoDescanso} min");
            }

            _context.HorarioDescansos.Add(new HorarioDescanso
            {
                IdEmpleado = empleado.IdEmpleado,
                TiempoDescanso = tiempoDescanso,
                Fecha = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Descanso guardado correctamente";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> VerHorario()
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var empleado = user?.IdEmpleadoNavigation;

            if (empleado == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }
            var horarios = await _context.Horarios
                .Include(h => h.IdEmpleadoNavigation)
                .Where(h => h.IdEmpleado == empleado.IdEmpleado)
                .ToListAsync();

            return View(horarios);
        }

    }
}
