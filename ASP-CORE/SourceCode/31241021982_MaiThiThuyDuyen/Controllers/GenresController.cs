
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using _31241021982_MaiThiThuyDuyen.Data;
using _31241021982_MaiThiThuyDuyen.Models;

namespace _31241021982_MaiThiThuyDuyen.Controllers;

[Authorize(Roles = "Admin")]
public class GenresController : Controller
{
    private readonly ApplicationDbContext _context;

    public GenresController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var genres = await _context.Genres
            .Include(g => g.Movies)
            .ToListAsync();

        return View(genres);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Genre genre)
    {
        if (ModelState.IsValid)
        {
            _context.Add(genre);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(genre);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var genre = await _context.Genres.FindAsync(id);

        return genre == null ? NotFound() : View(genre);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Genre genre)
    {
        if (id != genre.ID) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(genre);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(genre);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var genre = await _context.Genres.FindAsync(id);

        if (genre != null &&
            !await _context.Movies.AnyAsync(m => m.GenreID == id))
        {
            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
