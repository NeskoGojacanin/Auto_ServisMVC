using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class UslugasController : Controller
{
    private readonly Auto_Servis_context _context;

    public UslugasController(Auto_Servis_context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Usluga.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usluga = await _context.Usluga
            .FirstOrDefaultAsync(m => m.id_usluga == id);

        if (usluga == null)
        {
            return NotFound();
        }

        return View(usluga);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_usluga,naziv,opis,cijena,trajanje")] Usluga usluga)
    {
        if (ModelState.IsValid)
        {
            _context.Add(usluga);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(usluga);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usluga = await _context.Usluga.FindAsync(id);

        if (usluga == null)
        {
            return NotFound();
        }

        return View(usluga);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_usluga,naziv,opis,cijena,trajanje")] Usluga usluga)
    {
        if (id != usluga.id_usluga)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(usluga);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UslugaExists(usluga.id_usluga))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(usluga);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usluga = await _context.Usluga
            .FirstOrDefaultAsync(m => m.id_usluga == id);

        if (usluga == null)
        {
            return NotFound();
        }

        return View(usluga);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var usluga = await _context.Usluga.FindAsync(id);

        if (usluga != null)
        {
            _context.Usluga.Remove(usluga);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool UslugaExists(int id)
    {
        return _context.Usluga.Any(e => e.id_usluga == id);
    }
}