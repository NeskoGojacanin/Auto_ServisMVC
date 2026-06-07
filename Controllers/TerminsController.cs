using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class TerminsController : Controller
{
    private readonly Auto_Servis_context _context;

    public TerminsController(Auto_Servis_context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Termin.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var termin = await _context.Termin
            .FirstOrDefaultAsync(m => m.id_termin == id);

        if (termin == null)
        {
            return NotFound();
        }

        return View(termin);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("id_termin,datum,vrijeme,status_termina,id_vozilo")]
        Termin termin)
    {
        if (ModelState.IsValid)
        {
            _context.Add(termin);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(termin);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var termin = await _context.Termin.FindAsync(id);

        if (termin == null)
        {
            return NotFound();
        }

        return View(termin);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("id_termin,datum,vrijeme,status_termina,id_vozilo")]
        Termin termin)
    {
        if (id != termin.id_termin)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(termin);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TerminExists(termin.id_termin))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(termin);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var termin = await _context.Termin
            .FirstOrDefaultAsync(m => m.id_termin == id);

        if (termin == null)
        {
            return NotFound();
        }

        return View(termin);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var termin = await _context.Termin.FindAsync(id);

        if (termin != null)
        {
            _context.Termin.Remove(termin);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool TerminExists(int id)
    {
        return _context.Termin.Any(e => e.id_termin == id);
    }
}