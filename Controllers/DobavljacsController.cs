using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class DobavljacsController : Controller
{
    private readonly Auto_Servis_context _context;

    public DobavljacsController(Auto_Servis_context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Dobavljac.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dobavljac = await _context.Dobavljac
            .FirstOrDefaultAsync(m => m.id_dobavljac == id);

        if (dobavljac == null)
        {
            return NotFound();
        }

        return View(dobavljac);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_dobavljac,naziv,telefon,email")] Dobavljac dobavljac)
    {
        if (ModelState.IsValid)
        {
            _context.Add(dobavljac);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(dobavljac);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dobavljac = await _context.Dobavljac.FindAsync(id);

        if (dobavljac == null)
        {
            return NotFound();
        }

        return View(dobavljac);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_dobavljac,naziv,telefon,email")] Dobavljac dobavljac)
    {
        if (id != dobavljac.id_dobavljac)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(dobavljac);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DobavljacExists(dobavljac.id_dobavljac))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(dobavljac);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dobavljac = await _context.Dobavljac
            .FirstOrDefaultAsync(m => m.id_dobavljac == id);

        if (dobavljac == null)
        {
            return NotFound();
        }

        return View(dobavljac);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dobavljac = await _context.Dobavljac.FindAsync(id);

        if (dobavljac != null)
        {
            _context.Dobavljac.Remove(dobavljac);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool DobavljacExists(int id)
    {
        return _context.Dobavljac.Any(e => e.id_dobavljac == id);
    }
}