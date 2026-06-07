using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class IznajmljivanjeZamjenskogVozilasController : Controller
{
    private readonly Auto_Servis_context _context;

    public IznajmljivanjeZamjenskogVozilasController(Auto_Servis_context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.IznajmljivanjeZamjenskogVozila.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var iznajmljivanje = await _context.IznajmljivanjeZamjenskogVozila
            .FirstOrDefaultAsync(m => m.id_iznajmljivanje == id);

        if (iznajmljivanje == null)
        {
            return NotFound();
        }

        return View(iznajmljivanje);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_iznajmljivanje,datum_preuzimanja,datum_vracanja,id_zamjensko_vozilo,id_klijent,id_nalog")] IznajmljivanjeZamjenskogVozila iznajmljivanje)
    {
        if (ModelState.IsValid)
        {
            _context.Add(iznajmljivanje);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(iznajmljivanje);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var iznajmljivanje = await _context.IznajmljivanjeZamjenskogVozila.FindAsync(id);

        if (iznajmljivanje == null)
        {
            return NotFound();
        }

        return View(iznajmljivanje);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_iznajmljivanje,datum_preuzimanja,datum_vracanja,id_zamjensko_vozilo,id_klijent,id_nalog")] IznajmljivanjeZamjenskogVozila iznajmljivanje)
    {
        if (id != iznajmljivanje.id_iznajmljivanje)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(iznajmljivanje);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IznajmljivanjeZamjenskogVozilaExists(iznajmljivanje.id_iznajmljivanje))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(iznajmljivanje);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var iznajmljivanje = await _context.IznajmljivanjeZamjenskogVozila
            .FirstOrDefaultAsync(m => m.id_iznajmljivanje == id);

        if (iznajmljivanje == null)
        {
            return NotFound();
        }

        return View(iznajmljivanje);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var iznajmljivanje = await _context.IznajmljivanjeZamjenskogVozila.FindAsync(id);

        if (iznajmljivanje != null)
        {
            _context.IznajmljivanjeZamjenskogVozila.Remove(iznajmljivanje);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool IznajmljivanjeZamjenskogVozilaExists(int id)
    {
        return _context.IznajmljivanjeZamjenskogVozila.Any(e => e.id_iznajmljivanje == id);
    }
}