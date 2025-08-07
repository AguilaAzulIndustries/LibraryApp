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
    [Route("[controller]/[action]")]
    public class PrestamosController : Controller
    {
        private readonly LibraryAppDBContext _context;

        public PrestamosController(LibraryAppDBContext context)
        {
            _context = context;
        }

        // GET: Prestamos
        //public async Task<IActionResult> Index()
        //{
        //    var libraryAppDBContext = _context.Prestamos.Include(p => p.Estudiante).Include(p => p.Existencia).Include(p => p.Mora);
        //    return View(await libraryAppDBContext.ToListAsync());
        //}

        public async Task<IActionResult> Index(string searchString)
        {
            if (_context.Prestamos == null)
            {
                return Problem("El contexto es nulo.");
            }
            var prestamos = _context.Prestamos.Include(e => e.Mora)
                .Include(e =>e.Estudiante).Include(e =>e.Existencia)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                prestamos = prestamos.Where(e => e.Estudiante.Nombre.Contains(searchString));
            }
            return View(await prestamos.ToListAsync());
        }
        [HttpPost]
        public string Index(string searchString, bool notUsed)
        {
            // Aquí puedes manejar la lógica de búsqueda si es necesario
            return "From [HTTPPOST]Index:filter on " + searchString;
        }

        // GET: Prestamos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamo = await _context.Prestamos
                .Include(p => p.Estudiante)
                .Include(p => p.Existencia)
                .Include(p => p.Mora)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (prestamo == null)
            {
                return NotFound();
            }

            return View(prestamo);
        }

        // GET: Prestamos/Create
        [Route("/Prestamos/Create")]
        [Route("/Prestamos/Registrar")]
        public IActionResult Create()
        {
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre");
            ViewData["ExistenciaId"] = new SelectList(_context.Existencias, "Id", "CodigoBarras");
            ViewData["MoraId"] = new SelectList(_context.Moras, "Id", "Descripcion");
            return View();
        }

        // POST: Prestamos/Create
        //POST: Prestamos/Registar
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Route("/Prestamos/Create")]
        [Route("/Prestamos/Registrar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EstudianteId,ExistenciaId")] Prestamo prestamo)
        {
            ModelState.Remove("MoraId");
            ModelState.Remove("Mora");
            ModelState.Remove("Estudiante");
            ModelState.Remove("Existencia");

            // Verificar disponibilidad del libro
            var existencia = await _context.Existencias
                .Include(e => e.Estado)
                .FirstOrDefaultAsync(e => e.Id == prestamo.ExistenciaId);

            if (existencia == null)
            {
                ModelState.AddModelError("ExistenciaId", "El ejemplar seleccionado no existe.");
            }
            else if (existencia.Estado.Nombre == "Prestado")
            {
                ModelState.AddModelError("ExistenciaId", "El ejemplar seleccionado ya está prestado.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", prestamo.EstudianteId);
                ViewData["ExistenciaId"] = new SelectList(_context.Existencias, "Id", "CodigoBarras", prestamo.ExistenciaId);
                return View(prestamo);
            }

            // Crear mora "sin mora"
            var moraSinMora = new Mora
            {
                FechaRegistro = DateTime.Now,
                FechaVencimiento = DateTime.Now,
                tipoMora = "Sin Mora",
                Descripcion = "No tiene mora",
                CantidadDias = 0,
                MontoPagado = 0m
            };

            _context.Moras.Add(moraSinMora);
            await _context.SaveChangesAsync();

            prestamo.MoraId = moraSinMora.Id;
            prestamo.FechaPrestamo = DateTime.Now;
            prestamo.FechaDevolucion = prestamo.FechaPrestamo.AddDays(2);
            prestamo.FechaRegistro = null;

            _context.Add(prestamo);

            // Cambiar el estado del ejemplar a "Prestado"
            existencia.Estado = await _context.Estados.FirstOrDefaultAsync(e => e.Nombre == "Prestado");

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Prestamos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo == null)
            {
                return NotFound();
            }
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", prestamo.EstudianteId);
            ViewData["ExistenciaId"] = new SelectList(_context.Existencias, "Id", "CodigoBarras", prestamo.ExistenciaId);
            ViewData["MoraId"] = new SelectList(_context.Moras, "Id", "Descripcion", prestamo.MoraId);
            return View(prestamo);
        }

        // POST: Prestamos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FechaRegistro,EstudianteId,ExistenciaId")] Prestamo prestamo)
        {
            ModelState.Remove("MoraId");
            ModelState.Remove("Mora");
            ModelState.Remove("Estudiante");
            ModelState.Remove("Existencia");

            if (id != prestamo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Obtener el préstamo original (incluyendo la mora)
                    var prestamoOriginal = await _context.Prestamos
                        .Include(p => p.Mora)
                        .FirstOrDefaultAsync(p => p.Id == id);

                    if (prestamoOriginal == null)
                        return NotFound();

                    // No permitir cambiar FechaPrestamo ni FechaDevolucion
                    prestamoOriginal.EstudianteId = prestamo.EstudianteId;
                    prestamoOriginal.ExistenciaId = prestamo.ExistenciaId;
                    prestamoOriginal.FechaRegistro = prestamo.FechaRegistro;

                    // Actualizar la mora asociada
                    if (prestamoOriginal.Mora != null && prestamo.FechaRegistro.HasValue)
                    {
                        var diasMora = (prestamo.FechaRegistro.Value.Date - prestamoOriginal.FechaDevolucion.Date).Days;
                        prestamoOriginal.Mora.FechaRegistro = prestamo.FechaRegistro.Value;
                        prestamoOriginal.Mora.CantidadDias = diasMora > 0 ? diasMora : 0;
                        prestamoOriginal.Mora.tipoMora = diasMora > 0 ? "Con Mora" : "Sin Mora";
                        prestamoOriginal.Mora.Descripcion = diasMora > 0 ? $"Retraso de {diasMora} días" : "No tiene mora";
                        prestamoOriginal.Mora.FechaVencimiento = prestamoOriginal.FechaDevolucion;
                        // El monto se recalcula automáticamente en el setter de CantidadDias
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PrestamoExists(prestamo.Id))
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
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", prestamo.EstudianteId);
            ViewData["ExistenciaId"] = new SelectList(_context.Existencias, "Id", "CodigoBarras", prestamo.ExistenciaId);
            ViewData["MoraId"] = new SelectList(_context.Moras, "Id", "Descripcion", prestamo.MoraId);
            return View(prestamo);
        }

        // GET: Prestamos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamo = await _context.Prestamos
                .Include(p => p.Estudiante)
                .Include(p => p.Existencia)
                .Include(p => p.Mora)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (prestamo == null)
            {
                return NotFound();
            }

            return View(prestamo);
        }

        // POST: Prestamos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo != null)
            {
                _context.Prestamos.Remove(prestamo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PrestamoExists(int id)
        {
            return _context.Prestamos.Any(e => e.Id == id);
        }
    }
}
