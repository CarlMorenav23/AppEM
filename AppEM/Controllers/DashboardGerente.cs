using AppEM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkiaSharp;

namespace AppEM.Controllers
{
    [Authorize(Roles = "Gerente")]
    public class DashboardGerente : Controller
    {
        private readonly EmpresaContext _context; // Contexto de la base de datos de forma privada

        public DashboardGerente(EmpresaContext context) // Constructor. Sirve para inicializar el contexto de la base de datos
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var idusuario = int.Parse(s: User.FindFirst("IdUsuario").Value); // Obtenemos el id del usuario logueado ya sea sea gerente o empleado

            var user = await _context.Users // Buscamos el usuario en la base de datos
                .Include(u => u.IdGerenteNavigation) // Se incluye el ID de la tabla Gerente
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario); // Buscamos el usuario por su ID

            var gerente = user?.IdGerenteNavigation; // Obtenemos el ID del gerente como usuario

            if (gerente == null) // Si el gerente es nulo, significa que no se encontró el usuario
            {
                return RedirectToAction("Login", "Cuenta"); // Redirigimos a la página de login
            }

            return View(gerente);
        }

        public async Task<IActionResult> ListaEmpleados() // Lista de empleados por gerente
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value); // Obtenemos el id del usuario gerente ya logueado

            var user = await _context.Users // Buscamos el usuario en la base de datos
                .Include(u => u.IdGerenteNavigation) // Se incluye el ID de la tabla Gerente
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario); // Buscamos el usuario por su ID

            var gerente = user?.IdGerenteNavigation; // Obtenemos el ID del gerente como usuario

            var empleadosPuesto = await _context.Empleados // Buscamos los empleados en la base de datos
                .Include(e => e.IdPuestoNavigation) // Se incluye el ID del puesto
                .Where(e => e.IdGerente == gerente.IdGerente) // Filtramos los empleados por el ID del gerente
                .ToListAsync(); // Obtenemos la lista de empleados


            if (gerente == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }
            var empleados = await _context.Empleados // Buscamos los empleados en la base de datos
                .Where(e => e.IdGerente == gerente.IdGerente) // Filtramos los empleados por el ID del gerente
                .ToListAsync(); // Obtenemos la lista de empleados
            return View(empleados); // Retornamos la vista de empleados
        }

        public async Task<IActionResult> VerActividades(int IdEmpleado) // Muestra las actividades de un empleado
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var gerente = user?.IdGerenteNavigation;

            var empleado = await _context.Empleados
                .Include(e => e.Actividades)
                .FirstOrDefaultAsync(e => e.IdEmpleado == IdEmpleado && e.IdGerente == gerente.IdGerente);

            if (empleado == null)
            {
                return RedirectToAction("ListaEmpleados");
            }

            ViewBag.Empleado = empleado.Nombre;
            return View(empleado.Actividades);
        }

        [HttpGet]
        public async Task<IActionResult> RegistrarActividad()
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var gerente = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);


            var empleados = await _context.Empleados
                .Where(e => e.IdGerente == gerente!.IdGerenteNavigation.IdGerente)
                .ToListAsync();

            ViewBag.Empleados = new SelectList(empleados, "IdEmpleado", "Nombre");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarActividad(Actividade actividad)
        {
            if (ModelState.IsValid)
            {
                actividad.Estado = 0; // Estado inicial: 0 = Pendiente
                //actividad.FechaAsignada = DateOnly.FromDateTime(DateTime.Now);

                _context.Actividades.Add(actividad);
                await _context.SaveChangesAsync();

                return RedirectToAction("ListaEmpleados");
            }
            return View(actividad);
        }

        [HttpGet]
        public async Task<IActionResult> Evaluar(int idAct) // Aqui se recibe el id de la actividad. Sirve para evaluar la actividad de un empleado
        {
            var actividad = await _context.Actividades // Buscamos la actividad en la base de datos
                .Include(a => a.IdEmpleadoNavigation) // Se incluye el ID del empleado
                .FirstOrDefaultAsync(a => a.IdActivity == idAct); // Obtienemos la actividad por el ID del empleado

            if (actividad == null) // Si la actividad es nula, significa que no se encontró
            {
                return NotFound(); // Retornamos un error 404
            }

            ViewBag.NombreEmpleado = actividad.IdEmpleadoNavigation?.Nombre; // Obtenemos el nombre del empleado

            var evaluacion = new Evaluacion // Creamos una nueva evaluacion
            {
                Actividad = actividad.IdActivity // Asignamos la actividad a la evaluacion
            };

            return View(evaluacion); // Retornamos la vista de evaluacion
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Evaluar(Evaluacion evaluacion) // Aqui se recibe la evaluacion de la actividad
        {
            if (ModelState.IsValid)
            {
                evaluacion.FechaEvaluacion = DateOnly.FromDateTime(DateTime.Now); // Se asigna la fecha de la evaluacion
                _context.Evaluacions.Add(evaluacion); // Se agrega la evaluacion a la base de datos
                await _context.SaveChangesAsync(); // Se guardan los cambios en la base de datos

                return RedirectToAction("VerActividades");  // Redirigimos a la vista de actividades
            }
            return View(evaluacion); // Se retorna la vista de evaluacion
        }

        public async Task<IActionResult> ListaEvaluacion()
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value); // Obtenemos el id del usuario gerente ya logueado

            var gerente = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            if (gerente == null)
                return NotFound();

            var evaluacion = await _context.Evaluacions
                .Include(e => e.ActividadNavigation)
                    .ThenInclude(a => a.IdEmpleadoNavigation)
                .Where(e =>
                    e.ActividadNavigation != null &&
                    e.ActividadNavigation.IdEmpleadoNavigation.IdGerente == gerente.IdGerenteNavigation.IdGerente)
                .ToListAsync();

            return View(evaluacion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarReporte(int idEvaluacion) // Genera un reporte de la evaluacion
        {
            var evaluacion = await _context.Evaluacions // Buscamos la evaluacion en la base de datos
                .Include(e => e.ActividadNavigation!) // Se incluye el ID de la actividad
                    .ThenInclude(a => a.IdEmpleadoNavigation) // Se incluye el ID del empleado vinculado a la actividad
                .Include(e => e.ActividadNavigation!.IdEmpleadoNavigation!.IdGerenteNavigation) // Se incluye el ID del gerente vinculado al empleado
                .FirstOrDefaultAsync(e => e.Clave == idEvaluacion); // Buscamos la evaluacion por su ID

            if (evaluacion == null) // Si la evaluacion es nula, significa que no se encontró
                return NotFound();

            var empleado = evaluacion.ActividadNavigation.IdEmpleadoNavigation;
            var gerente = empleado.IdGerenteNavigation;

            byte[] pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(1, Unit.Inch);

                    page.Header()
                    .Text($"Reporte de Evaluación")
                    .FontSize(20)
                    .Bold()
                    .FontFamily("Arial");

                    page.Content()
                    .Column(colum =>
                    {
                        colum.Item().Text($"Reporte de Evaluación").FontSize(16).Bold().FontFamily("Arial");
                        colum.Item().Text($"Fecha de Evaluación: {evaluacion.FechaEvaluacion}");
                        colum.Item().Text($"Gerente: {gerente.Nombre} {gerente.ApPaterno} {gerente.ApMaterno}");
                        colum.Item().Text($"Empleado: {empleado.Nombre} {empleado.ApPaterno} {empleado.ApMaterno}");
                        colum.Item().Text($"Actividad: {evaluacion.ActividadNavigation.Descripcion}");
                        colum.Item().Text($"Calificación: {evaluacion.Calificacion}");
                        colum.Item().Text($"Comentarios: {evaluacion.Comentarios}");
                    });
                });
            }).GeneratePdf();

            var reporte = new Reporte
            {
                Evaluacion = evaluacion.Clave,
                FechaGeneracion = DateOnly.FromDateTime(DateTime.Now),
                Archivo = pdfBytes
            };

            _context.Reportes.Add(reporte);
            await _context.SaveChangesAsync();

            return File(pdfBytes, "application/pdf", $"Reporte_Evaluacion_{evaluacion.Clave}.pdf");
        }

        [HttpGet]
        public async Task<IActionResult> ListaReportes(int idReporte)
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value); // Obtenemos el id del usuario gerente ya logueado

            var user = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var gerente = user?.IdGerenteNavigation?.IdGerente; // Obtenemos el ID del gerente como usuario

            if (gerente == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var reportes = await _context.Reportes // Buscamos los reportes en la base de datos
                .Include(r => r.EvaluacionNavigation) // Se incluye el ID de la evaluacion
                    .ThenInclude(e => e.ActividadNavigation) // Se incluye el ID de la actividad vinculada a la evaluacion
                        .ThenInclude(a => a.IdEmpleadoNavigation) // Se incluye el ID del empleado vinculado a la actividad
                .Where(r => r.EvaluacionNavigation!.ActividadNavigation!.IdEmpleadoNavigation!.IdGerente == gerente)
                .ToListAsync();

            return View(reportes); // Retornamos la vista de reportes

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DescargarReporte(int id)
        {
            var reporte = await _context.Reportes
                .Include(r => r.EvaluacionNavigation)
                .FirstOrDefaultAsync(r => r.Folio == id);

            if (reporte == null)
                return NotFound();

            var empleado = reporte.EvaluacionNavigation?.ActividadNavigation?.IdEmpleadoNavigation?.Nombre ?? "Empleado";

            return File(reporte.Archivo, "application/pdf", $"Reporte_Evaluacion_{reporte.Folio}.pdf");
        }

        public async Task<IActionResult> HorariosEmpleado()
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);
            var user = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var gerente = user?.IdGerenteNavigation;

            if (gerente == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var horarios = await _context.Horarios
                .Include(h => h.IdEmpleadoNavigation)
                    .ThenInclude(e => e.IdGerenteNavigation)
                .Where(h => h.IdEmpleadoNavigation.IdGerente == gerente.IdGerente)
                .ToListAsync();

            return View(horarios);
        }

        [HttpGet]
        public async Task<IActionResult> AsignarHorario()
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var gerente = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var empleados = await _context.Empleados
                .Where(e => e.IdGerente == gerente!.IdGerenteNavigation.IdGerente)
                .ToListAsync();

            ViewBag.Empleados = new SelectList(empleados, "IdEmpleado", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsignarHorario(Horario horario)
        {
            if (ModelState.IsValid)
            {
                _context.Horarios.Add(horario);
                await _context.SaveChangesAsync();
                return RedirectToAction("HorariosEmpleado");
            }
            return View();
        }

        public async Task<IActionResult> Descansos()
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var gerente = user?.IdGerenteNavigation;

            if (gerente == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }
            var descansos = await _context.HorarioDescansos
                .Include(h => h.IdEmpleadoNavigation)
                    .ThenInclude(e => e.IdGerenteNavigation)
                .Where(h => h.IdEmpleadoNavigation.IdGerente == gerente.IdGerente)
                .ToListAsync();
            return View(descansos);
        }

        [HttpGet]
        public async Task<IActionResult> EditarActividad(int id)
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var gerente = user?.IdGerenteNavigation?.IdGerente;

            var actividad = await _context.Actividades
                .Include(a => a.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(a => a.IdActivity == id && a.IdEmpleadoNavigation!.IdGerente == gerente);

            if (actividad == null)
            {
                return NotFound();
            }
            return View(actividad);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarActividad(int IdActivity, string Descripcion, DateTime FechaAsignada, DateTime FechaLimite, byte Estado)
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var gerente = user?.IdGerenteNavigation?.IdGerente;

            var actividad = await _context.Actividades
                .Include(a => a.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(a => a.IdActivity == IdActivity && a.IdEmpleadoNavigation!.IdGerente == gerente);

            if (actividad == null)
            {
                return NotFound();
            }

            actividad.Descripcion = Descripcion;
            actividad.FechaAsignada = DateOnly.FromDateTime(FechaAsignada);
            actividad.FechaLimite = DateOnly.FromDateTime(FechaLimite);
            actividad.Estado = Estado;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Actividad editada correctamente.";

            return RedirectToAction("ListaEmpleados");
        }

        [HttpGet]
        public async Task<IActionResult> EditarHorario(int id)
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var gerente = user?.IdGerenteNavigation?.IdGerente;

            var horario = await _context.Horarios
                .Include(h => h.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(h => h.IdHorario == id && h.IdEmpleadoNavigation!.IdGerente == gerente);

            if (horario == null)
            {
                return NotFound();
            }
            return View(horario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarHorario(int IdHorario, TimeOnly HoraEntrada, TimeOnly HoraSalida)
        {
            var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

            var user = await _context.Users
                .Include(u => u.IdGerenteNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            var gerente = user?.IdGerenteNavigation?.IdGerente;

            var horario = await _context.Horarios
                .Include(h => h.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(h => h.IdHorario == IdHorario && h.IdEmpleadoNavigation!.IdGerente == gerente);

            if (horario == null) { 
                return NotFound(); 
            }

            horario.HoraEntrada = HoraEntrada;
            horario.HoraSalida = HoraSalida;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Horario modificado correctamente.";

            return RedirectToAction("HorariosEmpleado");
        }
    }
}
//var idusuario = int.Parse(User.FindFirst("IdUsuario").Value);

//var gerente = await _context.Users
//    .Include(u => u.IdGerenteNavigation)
//    .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);


//var empleados = await _context.Empleados
//    .Where(e => e.IdGerente == gerente!.IdGerenteNavigation.IdGerente)
//    .ToListAsync();

//ViewBag.Empleados = new SelectList(empleados, "IdEmpleado", "Nombre");

//return View();