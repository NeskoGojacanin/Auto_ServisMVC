using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class OcjenaKomentarsController : Controller
{
    private readonly Auto_Servis_context _context;

    public OcjenaKomentarsController(Auto_Servis_context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.OcjenaKomentar.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ocjenakomentar = await _context.OcjenaKomentar
            .FirstOrDefaultAsync(m => m.id_ocjena == id);

        if (ocjenakomentar == null)
        {
            return NotFound();
        }

        return View(ocjenakomentar);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("id_ocjena,ocjena,komentar,datum,id_klijent,id_nalog")]
        OcjenaKomentar ocjenakomentar)
    {
        if (ModelState.IsValid)
        {
            _context.Add(ocjenakomentar);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(ocjenakomentar);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ocjenakomentar = await _context.OcjenaKomentar.FindAsync(id);

        if (ocjenakomentar == null)
        {
            return NotFound();
        }

        return View(ocjenakomentar);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("id_ocjena,ocjena,komentar,datum,id_klijent,id_nalog")]
        OcjenaKomentar ocjenakomentar)
    {
        if (id != ocjenakomentar.id_ocjena)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(ocjenakomentar);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OcjenaKomentarExists(ocjenakomentar.id_ocjena))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(ocjenakomentar);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ocjenakomentar = await _context.OcjenaKomentar
            .FirstOrDefaultAsync(m => m.id_ocjena == id);

        if (ocjenakomentar == null)
        {
            return NotFound();
        }

        return View(ocjenakomentar);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ocjenakomentar = await _context.OcjenaKomentar.FindAsync(id);

        if (ocjenakomentar != null)
        {
            _context.OcjenaKomentar.Remove(ocjenakomentar);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool OcjenaKomentarExists(int id)
    {
        return _context.OcjenaKomentar.Any(e => e.id_ocjena == id);
    }
}