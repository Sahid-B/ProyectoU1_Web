using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakilaApp.Models;

namespace SakilaApp.Controllers;

[Authorize]
public class CategoriesController : Controller
{
    private readonly SakilaContext _context;

    public CategoriesController(SakilaContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        try
        {
            int pageSize = 10;
            var query = _context.Categories.Where(e => !e.IsDeleted);
            int total = await query.CountAsync();
            
            var items = await query.OrderByDescending(e => e.CategoryId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);

            return View(items);
        }
        catch (Exception ex)
        {
            return Content("Error al conectar con la base de datos: " + ex.Message);
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(byte id)
    {
        try
        {
            var item = await _context.Categories.FindAsync(id);
            if (item != null)
            {
                item.IsDeleted = true;
                _context.Update(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Categoría eliminada exitosamente.";
            }
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Hubo un problema interno, pero no se interrumpió la navegación.";
        }
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model)
    {
        if (ModelState.IsValid)
        {
            try {
                model.LastUpdate = DateTime.Now;
                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Creado exitosamente.";
                return RedirectToAction(nameof(Index));
            } catch (DbUpdateException ex) {
                TempData["Error"] = "Error de base de datos. Verifique los datos. " + ex.InnerException?.Message;
            }
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var model = await _context.Categories.FindAsync((byte)id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category model)
    {
        if (id != model.CategoryId) return NotFound();
        if (ModelState.IsValid)
        {
            try {
                model.LastUpdate = DateTime.Now;
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            } catch (DbUpdateException ex) {
                TempData["Error"] = "Error de base de datos. Verifique los datos. " + ex.InnerException?.Message;
            }
        }
        return View(model);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var model = await _context.Categories.FindAsync((byte)id);
        if (model == null) return NotFound();
        return View(model);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var model = await _context.Categories.FindAsync((byte)id);
        if (model == null) return NotFound();
        return View(model);
    }
}
