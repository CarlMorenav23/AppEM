using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AppEM.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AppEM.Controllers
{
    public class ReportesController : Controller
    {
        private readonly EmpresaContext _context;

        public ReportesController(EmpresaContext context)
        {
            _context = context;
        }

        // GET: Reportes
        public async Task<IActionResult> Index()
        {
            var empresaContext = _context.Reportes.Include(r => r.EvaluacionNavigation);
            return View(await empresaContext.ToListAsync());
        }

        // GET: Reportes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reporte = await _context.Reportes
                .Include(r => r.EvaluacionNavigation)
                .FirstOrDefaultAsync(m => m.Folio == id);
            if (reporte == null)
            {
                return NotFound();
            }

            return View(reporte);
        }

        // GET: Reportes/Create
        public IActionResult Create()
        {
            ViewData["Evaluacion"] = new SelectList(_context.Evaluacions, "Clave", "Clave");
            return View();
        }

        // POST: Reportes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Folio,Evaluacion,FechaGeneracion,Archivo")] Reporte reporte)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reporte);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Evaluacion"] = new SelectList(_context.Evaluacions, "Clave", "Clave", reporte.Evaluacion);
            return View(reporte);
        }

        // GET: Reportes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reporte = await _context.Reportes.FindAsync(id);
            if (reporte == null)
            {
                return NotFound();
            }
            ViewData["Evaluacion"] = new SelectList(_context.Evaluacions, "Clave", "Clave", reporte.Evaluacion);
            return View(reporte);
        }

        // POST: Reportes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Folio,Evaluacion,FechaGeneracion,Archivo")] Reporte reporte)
        {
            if (id != reporte.Folio)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reporte);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReporteExists(reporte.Folio))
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
            ViewData["Evaluacion"] = new SelectList(_context.Evaluacions, "Clave", "Clave", reporte.Evaluacion);
            return View(reporte);
        }

        // GET: Reportes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reporte = await _context.Reportes
                .Include(r => r.EvaluacionNavigation)
                .FirstOrDefaultAsync(m => m.Folio == id);
            if (reporte == null)
            {
                return NotFound();
            }

            return View(reporte);
        }

        // POST: Reportes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reporte = await _context.Reportes.FindAsync(id);
            if (reporte != null)
            {
                _context.Reportes.Remove(reporte);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReporteExists(int id)
        {
            return _context.Reportes.Any(e => e.Folio == id);
        }

        [HttpGet("DownloadReport/{id}")]
        public async Task<IActionResult> DownloadReport(int id)
        {
            var reporte = await _context.Reportes
                .FirstOrDefaultAsync(r => r.Evaluacion == id);

            if (reporte == null || reporte.Archivo == null)
            {
                return NotFound();
            }

            var empleado = reporte.EvaluacionNavigation?.ActividadNavigation?.IdEmpleadoNavigation?.Nombre ?? "Empleado";

            return File(reporte.Archivo, "application/pdf", $"{empleado}_Reporte_{reporte.Folio}.pdf");

        }
    }
}
