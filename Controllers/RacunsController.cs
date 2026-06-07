using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class RacunsController : Controller
{
    private readonly Auto_Servis_context _context;

    public RacunsController(Auto_Servis_context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Racun.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var racun = await _context.Racun
            .FirstOrDefaultAsync(m => m.id_racun == id);

        if (racun == null)
        {
            return NotFound();
        }

        return View(racun);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("id_racun,datum_izdavanja,ukupan_iznos,nacin_placanja,placen,id_nalog")]
        Racun racun)
    {
        if (ModelState.IsValid)
        {
            _context.Add(racun);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(racun);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var racun = await _context.Racun.FindAsync(id);

        if (racun == null)
        {
            return NotFound();
        }

        return View(racun);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("id_racun,datum_izdavanja,ukupan_iznos,nacin_placanja,placen,id_nalog")]
        Racun racun)
    {
        if (id != racun.id_racun)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(racun);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RacunExists(racun.id_racun))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(racun);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var racun = await _context.Racun
            .FirstOrDefaultAsync(m => m.id_racun == id);

        if (racun == null)
        {
            return NotFound();
        }

        return View(racun);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var racun = await _context.Racun.FindAsync(id);

        if (racun != null)
        {
            _context.Racun.Remove(racun);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool RacunExists(int id)
    {
        return _context.Racun.Any(e => e.id_racun == id);
    }
}