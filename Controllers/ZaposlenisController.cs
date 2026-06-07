using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]


public class ZaposlenisController : Controller
{
    private readonly Auto_Servis_context _context;

    public ZaposlenisController(Auto_Servis_context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Zaposleni.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var zaposleni = await _context.Zaposleni
            .FirstOrDefaultAsync(m => m.id_zaposleni == id);

        if (zaposleni == null)
        {
            return NotFound();
        }

        return View(zaposleni);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("id_zaposleni,ime,prezime,telefon,email,datum_zaposlenja,plata,tip_zaposlenog")]
        Zaposleni zaposleni)
    {
        if (ModelState.IsValid)
        {
            _context.Add(zaposleni);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(zaposleni);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var zaposleni = await _context.Zaposleni.FindAsync(id);

        if (zaposleni == null)
        {
            return NotFound();
        }

        return View(zaposleni);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("id_zaposleni,ime,prezime,telefon,email,datum_zaposlenja,plata,tip_zaposlenog")]
        Zaposleni zaposleni)
    {
        if (id != zaposleni.id_zaposleni)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(zaposleni);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ZaposleniExists(zaposleni.id_zaposleni))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(zaposleni);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var zaposleni = await _context.Zaposleni
            .FirstOrDefaultAsync(m => m.id_zaposleni == id);

        if (zaposleni == null)
        {
            return NotFound();
        }

        return View(zaposleni);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var zaposleni = await _context.Zaposleni.FindAsync(id);

        if (zaposleni != null)
        {
            _context.Zaposleni.Remove(zaposleni);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ZaposleniExists(int id)
    {
        return _context.Zaposleni.Any(e => e.id_zaposleni == id);
    }
}