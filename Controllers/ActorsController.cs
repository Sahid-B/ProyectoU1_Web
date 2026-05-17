using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakilaApp.Models;

namespace SakilaApp.Controllers;

[Authorize]
public class ActorsController : Controller
{
    private readonly SakilaContext _context;
    
    public ActorsController(SakilaContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Actors.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var actor = await _context.Actors.FirstOrDefaultAsync(m => m.ActorId == id);
        if (actor == null) return NotFound();
        return View(actor);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ActorId,FirstName,LastName")] Actor actor)
    {
        if (ModelState.IsValid)
        {
            actor.LastUpdate = DateTime.Now;
            _context.Add(actor);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Actor creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(actor);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var actor = await _context.Actors.FindAsync(id);
        if (actor == null) return NotFound();
        return View(actor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ActorId,FirstName,LastName")] Actor actor)
    {
        if (id != actor.ActorId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                actor.LastUpdate = DateTime.Now;
                _context.Update(actor);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Actor actualizado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActorExists(actor.ActorId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(actor);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var actor = await _context.Actors.FirstOrDefaultAsync(m => m.ActorId == id);
        if (actor == null) return NotFound();
        return View(actor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var actor = await _context.Actors.FindAsync(id);
        if (actor != null)
        {
            _context.Actors.Remove(actor);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Actor eliminado exitosamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool ActorExists(int id)
    {
        return _context.Actors.Any(e => e.ActorId == id);
    }
}
