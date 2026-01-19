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
    public class HorarioDescansoesController : Controller
    {
        private readonly EmpresaContext _context;

        public HorarioDescansoesController(EmpresaContext context)
        {
            _context = context;
        }

        // GET: HorarioDescansoes
        public async Task<IActionResult> Index()
        {
            var empresaContext = _context.HorarioDescansos.Include(h => h.IdEmpleadoNavigation);
            return View(await empresaContext.ToListAsync());
        }

        // GET: HorarioDescansoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horarioDescanso = await _context.HorarioDescansos
                .Include(h => h.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (horarioDescanso == null)
            {
                return NotFound();
            }

            return View(horarioDescanso);
        }

        // GET: HorarioDescansoes/Create
        public IActionResult Create()
        {
            ViewData["IdEmpleado"] = new SelectList(_context.Empleados, "IdEmpleado", "IdEmpleado");
            return View();
        }

        // POST: HorarioDescansoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdEmpleado,TiempoDescanso,Fecha")] HorarioDescanso horarioDescanso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(horarioDescanso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdEmpleado"] = new SelectList(_context.Empleados, "IdEmpleado", "IdEmpleado", horarioDescanso.IdEmpleado);
            return View(horarioDescanso);
        }

        // GET: HorarioDescansoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horarioDescanso = await _context.HorarioDescansos.FindAsync(id);
            if (horarioDescanso == null)
            {
                return NotFound();
            }
            ViewData["IdEmpleado"] = new SelectList(_context.Empleados, "IdEmpleado", "IdEmpleado", horarioDescanso.IdEmpleado);
            return View(horarioDescanso);
        }

        // POST: HorarioDescansoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdEmpleado,TiempoDescanso,Fecha")] HorarioDescanso horarioDescanso)
        {
            if (id != horarioDescanso.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(horarioDescanso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HorarioDescansoExists(horarioDescanso.Id))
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
            ViewData["IdEmpleado"] = new SelectList(_context.Empleados, "IdEmpleado", "IdEmpleado", horarioDescanso.IdEmpleado);
            return View(horarioDescanso);
        }

        // GET: HorarioDescansoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horarioDescanso = await _context.HorarioDescansos
                .Include(h => h.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (horarioDescanso == null)
            {
                return NotFound();
            }

            return View(horarioDescanso);
        }

        // POST: HorarioDescansoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var horarioDescanso = await _context.HorarioDescansos.FindAsync(id);
            if (horarioDescanso != null)
            {
                _context.HorarioDescansos.Remove(horarioDescanso);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HorarioDescansoExists(int id)
        {
            return _context.HorarioDescansos.Any(e => e.Id == id);
        }
    }
}
