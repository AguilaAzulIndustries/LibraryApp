using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;

namespace LibraryApp.Controllers
{
    public class MorasController : Controller
    {
        private readonly LibraryAppDBContext _context;

        public MorasController(LibraryAppDBContext context)
        {
            _context = context;
        }

        // GET: Moras
        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.Moras.ToListAsync());
        //}

        public async Task<IActionResult> Index(string searchString)
        {
            if (_context.Moras == null)
            {
                return Problem("El contexto es nulo.");
            }
            var Moras = _context.Moras
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                Moras = Moras.Where(e => e.tipoMora.Contains(searchString));
            }
            return View(await Moras.ToListAsync());
        }
        [HttpPost]
        public string Index(string searchString, bool notUsed)
        {
            // Aquí puedes manejar la lógica de búsqueda si es necesario
            return "From [HTTPPOST]Index:filter on " + searchString;
        }


        // GET: Moras/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mora = await _context.Moras
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mora == null)
            {
                return NotFound();
            }

            return View(mora);
        }

        // GET: Moras/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Moras/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FechaRegistro,FechaVencimiento,tipoMora,Descripcion,CantidadDias,Monto,MontoPagado")] Mora mora)
        {
            ModelState.Remove("Prestamos"); // Remove the navigation property to avoid overposting
            if (ModelState.IsValid)
            {
                _context.Add(mora);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(mora);
        }

        // GET: Moras/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mora = await _context.Moras.FindAsync(id);
            if (mora == null)
            {
                return NotFound();
            }
            return View(mora);
        }

        // POST: Moras/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MontoPagado")] Mora mora)
        {
            if (id != mora.Id)
            {
                return NotFound();
            }

            // Obtener la mora original de la base de datos
            var moraOriginal = await _context.Moras.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (moraOriginal == null)
            {
                return NotFound();
            }

            // Validar que el monto pagado no sea mayor al monto original
            if (mora.MontoPagado > moraOriginal.Monto)
            {
                ModelState.AddModelError("MontoPagado", "El monto pagado no puede ser mayor al monto total.");
            }

            ModelState.Remove("FechaRegistro");
            ModelState.Remove("FechaVencimiento");
            ModelState.Remove("tipoMora");
            ModelState.Remove("Descripcion");
            ModelState.Remove("CantidadDias");
            ModelState.Remove("Monto");
            ModelState.Remove("Prestamos"); // Ya lo tienes en Create

            if (ModelState.IsValid)
            {
                try
                {
                    // Solo actualizar MontoPagado
                    moraOriginal.MontoPagado = mora.MontoPagado;
                    _context.Update(moraOriginal);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MoraExists(mora.Id))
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
            return View(mora);
        }

        // GET: Moras/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mora = await _context.Moras
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mora == null)
            {
                return NotFound();
            }

            return View(mora);
        }

        // POST: Moras/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mora = await _context.Moras.FindAsync(id);
            if (mora != null)
            {
                _context.Moras.Remove(mora);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MoraExists(int id)
        {
            return _context.Moras.Any(e => e.Id == id);
        }
    }
}
