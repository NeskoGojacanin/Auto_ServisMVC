using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class VoziloesController : Controller
{
    private readonly Auto_Servis_context _context;

    public VoziloesController(Auto_Servis_context context)
    {
        _context = context;
    }

    
    //PRETRAGA PO TABLICAMA  
    public async Task<IActionResult> Index(string tablice)
    {
        var vozila = _context.Vozilo.AsQueryable();

        if (!string.IsNullOrEmpty(tablice))
        {
            vozila = vozila.Where(v => v.tablice.Contains(tablice));
        }

        return View(await vozila.ToListAsync());
    
    
    
    }
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vozilo = await _context.Vozilo
            .FirstOrDefaultAsync(m => m.id_vozilo == id);

        if (vozilo == null)
        {
            return NotFound();
        }

        return View(vozilo);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("id_vozilo,marka,model,godiste,tablice,broj_sasije,kilometraza,id_klijent")]
        Vozilo vozilo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(vozilo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(vozilo);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vozilo = await _context.Vozilo.FindAsync(id);

        if (vozilo == null)
        {
            return NotFound();
        }

        return View(vozilo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("id_vozilo,marka,model,godiste,tablice,broj_sasije,kilometraza,id_klijent")]
        Vozilo vozilo)
    {
        if (id != vozilo.id_vozilo)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(vozilo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VoziloExists(vozilo.id_vozilo))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(vozilo);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vozilo = await _context.Vozilo
            .FirstOrDefaultAsync(m => m.id_vozilo == id);

        if (vozilo == null)
        {
            return NotFound();
        }

        return View(vozilo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var vozilo = await _context.Vozilo.FindAsync(id);

        if (vozilo != null)
        {
            _context.Vozilo.Remove(vozilo);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool VoziloExists(int id)
    {
        return _context.Vozilo.Any(e => e.id_vozilo == id);
    }
}