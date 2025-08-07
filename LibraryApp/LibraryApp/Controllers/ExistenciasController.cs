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
    public class ExistenciasController : Controller
    {
        private readonly LibraryAppDBContext _context;

        public ExistenciasController(LibraryAppDBContext context)
        {
            _context = context;
        }

        // GET: Existencias
        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.Existencias.ToListAsync());
        //}
        public async Task<IActionResult> Index(string searchString)
        {
            if (_context.Existencias == null)
            {
                return Problem("El contexto es nulo.");
            }
            var existencias = _context.Existencias.Include(e =>e.Biblioteca)
                .Include(e =>e.Libro).Include(e => e.Estado)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                existencias = existencias.Where(e => e.CodigoBarras.Contains(searchString));
            }
            return View(await existencias.ToListAsync());
        }
        [HttpPost]
        public string Index(string searchString, bool notUsed)
        {
            // Aquí puedes manejar la lógica de búsqueda si es necesario
            return "From [HTTPPOST]Index:filter on " + searchString;
        }

        // GET: Existencias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var existencia = await _context.Existencias
                .Include(e => e.Biblioteca)
                .Include(e => e.Estado)
                .Include(e => e.Libro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (existencia == null)
            {
                return NotFound();
            }

            return View(existencia);
        }

        // GET: Existencias/Create
        public IActionResult Create()
        {
            ViewData["BibliotecaId"] = new SelectList(_context.Bibliotecas, "Id", "Nombre");
            ViewData["estadoId"] = new SelectList(_context.Estados, "Id", "Nombre");
            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo");
            return View();
        }

        // POST: Existencias/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CodigoBarras,Coleccion,Signatura,BibliotecaId,LibroId,estadoId")] Existencia existencia)
        {
            ModelState.Remove("Biblioteca"); // Remove the navigation property to avoid overposting
            ModelState.Remove("Libro"); // Remove the navigation property to avoid overposting
            ModelState.Remove("Estado"); // Remove the navigation property to avoid overposting
            
            if (ModelState.IsValid)
            {
                existencia.FechaRegistro = DateTime.Now;
                _context.Add(existencia);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BibliotecaId"] = new SelectList(_context.Bibliotecas, "Id", "Nombre", existencia.BibliotecaId);
            ViewData["estadoId"] = new SelectList(_context.Estados, "Id", "Nombre", existencia.estadoId);
            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo", existencia.LibroId);
            return View(existencia);
        }

        // GET: Existencias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var existencia = await _context.Existencias.FindAsync(id);
            if (existencia == null)
            {
                return NotFound();
            }
            ViewData["BibliotecaId"] = new SelectList(_context.Bibliotecas, "Id", "Nombre", existencia.BibliotecaId);
            ViewData["estadoId"] = new SelectList(_context.Estados, "Id", "Nombre", existencia.estadoId);
            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo", existencia.LibroId);
            return View(existencia);
        }

        // POST: Existencias/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CodigoBarras,Coleccion,Signatura,FechaRegistro,BibliotecaId,LibroId,estadoId")] Existencia existencia)
        {
            ModelState.Remove("Biblioteca"); // Remove the navigation property to avoid overposting
            ModelState.Remove("Libro"); // Remove the navigation property to avoid overposting
            ModelState.Remove("Estado"); // Remove the navigation property to avoid overposting

            if (id != existencia.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(existencia);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExistenciaExists(existencia.Id))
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
            ViewData["BibliotecaId"] = new SelectList(_context.Bibliotecas, "Id", "Direccion", existencia.BibliotecaId);
            ViewData["estadoId"] = new SelectList(_context.Estados, "Id", "Descripcion", existencia.estadoId);
            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Autor", existencia.LibroId);
            return View(existencia);
        }

        // GET: Existencias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var existencia = await _context.Existencias
                .Include(e => e.Biblioteca)
                .Include(e => e.Estado)
                .Include(e => e.Libro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (existencia == null)
            {
                return NotFound();
            }

            return View(existencia);
        }

        // POST: Existencias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var existencia = await _context.Existencias.FindAsync(id);
            if (existencia != null)
            {
                _context.Existencias.Remove(existencia);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ExistenciaExists(int id)
        {
            return _context.Existencias.Any(e => e.Id == id);
        }
    }
}
