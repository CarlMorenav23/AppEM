using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AppEM.Models;

namespace AppEM.Controllers
{
    public class EvaluacionsController : Controller
    {
        private readonly EmpresaContext _context;

        public EvaluacionsController(EmpresaContext context)
        {
            _context = context;
        }

        // GET: Evaluacions
        public async Task<IActionResult> Index()
        {
            var empresaContext = _context.Evaluacions.Include(e => e.ActividadNavigation);
            return View(await empresaContext.ToListAsync());
        }

        // GET: Evaluacions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluacion = await _context.Evaluacions
                .Include(e => e.ActividadNavigation)
                .FirstOrDefaultAsync(m => m.Clave == id);

            var empleado = await _context.Empleados
                .Include(e => e.IdGerenteNavigation)
                .FirstOrDefaultAsync(m => m.IdEmpleado == id);
            if (evaluacion == null)
            {
                return NotFound();
            }

            return View(evaluacion);
        }

        // GET: Evaluacions/Create
        public IActionResult Create()
        {
            ViewData["Actividad"] = new SelectList(_context.Actividades, "IdActivity", "IdActivity");
            return View();
        }

        // POST: Evaluacions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Clave,FechaEvaluacion,Actividad,Calificacion,Comentarios")] Evaluacion evaluacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(evaluacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Actividad"] = new SelectList(_context.Actividades, "IdActivity", "IdActivity", evaluacion.Actividad);
            return View(evaluacion);
        }

        // GET: Evaluacions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluacion = await _context.Evaluacions.FindAsync(id);
            if (evaluacion == null)
            {
                return NotFound();
            }
            ViewData["Actividad"] = new SelectList(_context.Actividades, "IdActivity", "IdActivity", evaluacion.Actividad);
            return View(evaluacion);
        }

        // POST: Evaluacions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Clave,FechaEvaluacion,Actividad,Calificacion,Comentarios")] Evaluacion evaluacion)
        {
            if (id != evaluacion.Clave)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(evaluacion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EvaluacionExists(evaluacion.Clave))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Actividad"] = new SelectList(_context.Actividades, "IdActivity", "IdActivity", evaluacion.Actividad);
            return View(evaluacion);
        }

        // GET: Evaluacions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluacion = await _context.Evaluacions
                .Include(e => e.ActividadNavigation)
                .FirstOrDefaultAsync(m => m.Clave == id);
            if (evaluacion == null)
            {
                return NotFound();
            }

            return View(evaluacion);
        }

        // POST: Evaluacions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evaluacion = await _context.Evaluacions.FindAsync(id);
            if (evaluacion != null)
            {
                _context.Evaluacions.Remove(evaluacion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EvaluacionExists(int id)
        {
            return _context.Evaluacions.Any(e => e.Clave == id);
        }
    }
}
