using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakilaApp.Models;

namespace SakilaApp.Controllers;

[Authorize]
public class FilmsController : Controller
{
    private readonly SakilaContext _context;

    public FilmsController(SakilaContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        try
        {
            int pageSize = 10;
            // ELIMINACIÓN LÓGICA: Filtramos para que solo traiga los registros que NO están eliminados
            var query = _context.Films.Where(f => !f.IsDeleted);
            int total = await query.CountAsync();
            
            // PAGINACIÓN LÓGICA: Usamos Skip y Take para no sobrecargar la memoria trayendo todo de golpe
            var films = await query.OrderByDescending(f => f.FilmId)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();
            
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);

            return View(films);
        }
        catch (Exception ex)
        {
            // Si falla, te mostrará el error en texto simple
            return Content("Error al conectar con la base de datos: " + ex.Message);
        }
    }

    // GET: Films/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var film = await _context.Films
            .FirstOrDefaultAsync(m => m.FilmId == id.Value);

        if (film == null) return NotFound();

        return View(film);
    }

    // GET: Films/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Films/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FilmId,Title,Description,ReleaseYear,RentalDuration,RentalRate,Length,ReplacementCost,Rating,LanguageId,OriginalLanguageId,LastUpdate")] Film film)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (film.LanguageId == 0) film.LanguageId = 1; // 1 = English by default
                if (film.RentalDuration == 0) film.RentalDuration = 3;
                if (film.RentalRate == 0) film.RentalRate = 4.99m;
                if (film.ReplacementCost == 0) film.ReplacementCost = 19.99m;
                if (film.OriginalLanguageId == 0) film.OriginalLanguageId = null;

                film.LastUpdate = DateTime.Now;
                _context.Add(film);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Película creada exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                // Un cuadro con mensaje tipo error
                TempData["Error"] = "Error de: Instrucción INSERT en conflicto con la restricción FOREIGN KEY (Idioma no válido).";
            }
            catch (Exception)
            {
                TempData["Error"] = "Error de: Ocurrió un error inesperado al intentar crear la película.";
            }
        }
        return View(film);
    }

    // GET: Films/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var film = await _context.Films.FindAsync(id.Value);
        if (film == null) return NotFound();
        return View(film);
    }

    // POST: Films/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("FilmId,Title,Description,ReleaseYear,RentalDuration,RentalRate,Length,ReplacementCost,Rating,LanguageId,OriginalLanguageId,LastUpdate")] Film film)
    {
        if (id != film.FilmId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                if (film.LanguageId == 0) film.LanguageId = 1;
                if (film.OriginalLanguageId == 0) film.OriginalLanguageId = null;
                
                film.LastUpdate = DateTime.Now;
                _context.Update(film);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Película actualizada exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FilmExists(film.FilmId)) return NotFound();
                else throw;
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Error de: Instrucción de actualización en conflicto con la restricción FOREIGN KEY (Idioma no válido).";
            }
            catch (Exception)
            {
                TempData["Error"] = "Error de: Ocurrió un error inesperado al intentar actualizar la película.";
            }
        }
        return View(film);
    }

    // GET: Films/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var film = await _context.Films
            .FirstOrDefaultAsync(m => m.FilmId == id.Value);
        if (film == null) return NotFound();

        return View(film);
    }

    // POST: Films/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                // ELIMINACIÓN LÓGICA: En lugar de borrar de la base de datos, cambiamos su estado
                film.IsDeleted = true;
                _context.Update(film);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Película eliminada exitosamente.";
            }
        }
        catch (Exception)
        {
            // MANEJO DE ERRORES: Inactivar una película no muestra errores de base de datos al usuario,
            // se atrapa el error silenciosamente y solo se notifica en la interfaz.
            TempData["ErrorMessage"] = "Hubo un problema interno, pero no se interrumpió la navegación.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool FilmExists(int id)
    {
        return _context.Films.Any(e => e.FilmId == id);
    }
}