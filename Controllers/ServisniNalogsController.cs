using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class ServisniNalogsController : Controller
{
    private readonly Auto_Servis_context _context;

    public ServisniNalogsController(Auto_Servis_context context)
    {
        _context = context;
    }

    //PRETRAGA NALOGA

    public async Task<IActionResult> Index(string status, string prioritet, int? id_zaposleni)
    {
        var nalozi = _context.ServisniNalog.AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            bool statusBool = status == "1";
            nalozi = nalozi.Where(n => n.status == statusBool);
        }

        if (!string.IsNullOrEmpty(prioritet))
        {
            nalozi = nalozi.Where(n => n.prioritet.Contains(prioritet));
        }

        if (id_zaposleni != null)
        {
            nalozi = nalozi.Where(n => n.id_zaposleni == id_zaposleni);
        }

        return View(await nalozi.ToListAsync());
    }





    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var servisninalog = await _context.ServisniNalog
            .FirstOrDefaultAsync(m => m.id_nalog == id);

        if (servisninalog == null)
        {
            return NotFound();
        }

        return View(servisninalog);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("id_nalog,datum_otvaranja,datum_zatvaranja,opis_kvara,cijena,prioritet,status,id_vozilo,id_zaposleni,id_termin")]
        ServisniNalog servisninalog)
    {
        if (ModelState.IsValid)
        {
            _context.Add(servisninalog);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(servisninalog);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var servisninalog = await _context.ServisniNalog.FindAsync(id);

        if (servisninalog == null)
        {
            return NotFound();
        }

        return View(servisninalog);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("id_nalog,datum_otvaranja,datum_zatvaranja,opis_kvara,cijena,prioritet,status,id_vozilo,id_zaposleni,id_termin")]
        ServisniNalog servisninalog)
    {
        if (id != servisninalog.id_nalog)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(servisninalog);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServisniNalogExists(servisninalog.id_nalog))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(servisninalog);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var servisninalog = await _context.ServisniNalog
            .FirstOrDefaultAsync(m => m.id_nalog == id);

        if (servisninalog == null)
        {
            return NotFound();
        }

        return View(servisninalog);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var servisninalog = await _context.ServisniNalog.FindAsync(id);

        if (servisninalog != null)
        {
            _context.ServisniNalog.Remove(servisninalog);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ServisniNalogExists(int id)
    {
        return _context.ServisniNalog.Any(e => e.id_nalog == id);
    }
}