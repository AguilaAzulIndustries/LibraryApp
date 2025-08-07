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
    public class LibrosController : Controller
    {
        private readonly LibraryAppDBContext _context;

        public LibrosController(LibraryAppDBContext context)
        {
            _context = context;
        }

        // GET: Libros
        //public async Task<IActionResult> Index()
        //{
        //    var libraryAppDBContext = _context.Libros.Include(l => l.Genero);
        //    return View(await libraryAppDBContext.ToListAsync());
        //}
        public async Task<IActionResult> Index(string searchString)
        {
            if (_context.Libros == null)
            {
                return Problem("El contexto es nulo.");
            }
            var book = _context.Libros.Include(e => e.Genero)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                book = book.Where(e => e.Titulo.Contains(searchString));
            }
            return View(await book.ToListAsync());
        }
        [HttpPost]
        public string Index(string searchString, bool notUsed)
        {
            // Aquí puedes manejar la lógica de búsqueda si es necesario
            return "From [HTTPPOST]Index:filter on " + searchString;
        }

        // GET: Libros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libro = await _context.Libros
                .Include(l => l.Genero)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (libro == null)
            {
                return NotFound();
            }

            return View(libro);
        }

        // GET: Libros/Create
        public IActionResult Create()
        {
            ViewData["GeneroId"] = new SelectList(_context.Generos, "Id", "Nombre");
            return View();
        }

        // POST: Libros/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Titulo,Autor,FechaPublicacion,ISBN,CantidadCopias,FechaRegistro,Descripcion,Editorial,GeneroId")] Libro libro)
        {
            if (ModelState.IsValid)
                ModelState.Remove("Existencias"); // Remove Existencias if it exists in the model
            {
                _context.Add(libro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GeneroId"] = new SelectList(_context.Generos, "Id", "Nombre", libro.GeneroId);
            return View(libro);
        }

        // GET: Libros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libro = await _context.Libros.FindAsync(id);
            if (libro == null)
            {
                return NotFound();
            }
            ViewData["GeneroId"] = new SelectList(_context.Generos, "Id", "Nombre", libro.GeneroId);
            return View(libro);
        }

        // POST: Libros/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,Autor,FechaPublicacion,ISBN,CantidadCopias,FechaRegistro,Descripcion,Editorial,GeneroId")] Libro libro)
        {
            if (id != libro.Id)
            {
                return NotFound();
            }

            // Remover validación de propiedades de navegación que no se editan en el formulario
            ModelState.Remove("Existencias");
            ModelState.Remove("Genero");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(libro);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LibroExists(libro.Id))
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
            ViewData["GeneroId"] = new SelectList(_context.Generos, "Id", "Nombre", libro.GeneroId);
            return View(libro);
        }

        // GET: Libros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libro = await _context.Libros
                .Include(l => l.Genero)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (libro == null)
            {
                return NotFound();
            }

            return View(libro);
        }

        // POST: Libros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LibroExists(int id)
        {
            return _context.Libros.Any(e => e.Id == id);
        }
    }
}
