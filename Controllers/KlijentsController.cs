using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class KlijentsController : Controller
{
    private readonly Auto_Servis_context _context;

    public KlijentsController(Auto_Servis_context context)
    {
        _context = context;
    }

    //PRETRAGA PO IMENU 
    public async Task<IActionResult> Index(string ime)
    {
        var klijenti = _context.Klijent.AsQueryable();

        if (!string.IsNullOrEmpty(ime))
        {
            klijenti = klijenti.Where(k => k.ime.Contains(ime));
        }
        return View(await klijenti.ToListAsync());
    
    
    
    }




    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var klijent = await _context.Klijent
            .FirstOrDefaultAsync(m => m.id_klijent == id);

        if (klijent == null)
        {
            return NotFound();
        }

        return View(klijent);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_klijent,ime,prezime,telefon,adresa,id_korisnik")] Klijent klijent)
    {
        if (ModelState.IsValid)
        {
            _context.Add(klijent);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(klijent);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var klijent = await _context.Klijent.FindAsync(id);

        if (klijent == null)
        {
            return NotFound();
        }

        return View(klijent);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_klijent,ime,prezime,telefon,adresa,id_korisnik")] Klijent klijent)
    {
        if (id != klijent.id_klijent)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(klijent);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KlijentExists(klijent.id_klijent))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(klijent);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var klijent = await _context.Klijent
            .FirstOrDefaultAsync(m => m.id_klijent == id);

        if (klijent == null)
        {
            return NotFound();
        }

        return View(klijent);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var klijent = await _context.Klijent.FindAsync(id);

        if (klijent != null)
        {
            _context.Klijent.Remove(klijent);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool KlijentExists(int id)
    {
        return _context.Klijent.Any(e => e.id_klijent == id);
    }
}