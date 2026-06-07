using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]

public class ZamjenskoVoziloesController : Controller
{
    private readonly Auto_Servis_context _context;

    public ZamjenskoVoziloesController(Auto_Servis_context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.ZamjenskoVozilo.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var zamjenskovozilo = await _context.ZamjenskoVozilo
            .FirstOrDefaultAsync(m => m.id_zamjensko_vozilo == id);

        if (zamjenskovozilo == null)
        {
            return NotFound();
        }

        return View(zamjenskovozilo);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("id_zamjensko_vozilo,marka,model,registracija,status")]
        ZamjenskoVozilo zamjenskovozilo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(zamjenskovozilo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(zamjenskovozilo);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var zamjenskovozilo = await _context.ZamjenskoVozilo.FindAsync(id);

        if (zamjenskovozilo == null)
        {
            return NotFound();
        }

        return View(zamjenskovozilo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("id_zamjensko_vozilo,marka,model,registracija,status")]
        ZamjenskoVozilo zamjenskovozilo)
    {
        if (id != zamjenskovozilo.id_zamjensko_vozilo)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(zamjenskovozilo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ZamjenskoVoziloExists(zamjenskovozilo.id_zamjensko_vozilo))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(zamjenskovozilo);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var zamjenskovozilo = await _context.ZamjenskoVozilo
            .FirstOrDefaultAsync(m => m.id_zamjensko_vozilo == id);

        if (zamjenskovozilo == null)
        {
            return NotFound();
        }

        return View(zamjenskovozilo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var zamjenskovozilo = await _context.ZamjenskoVozilo.FindAsync(id);

        if (zamjenskovozilo != null)
        {
            _context.ZamjenskoVozilo.Remove(zamjenskovozilo);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ZamjenskoVoziloExists(int id)
    {
        return _context.ZamjenskoVozilo.Any(e => e.id_zamjensko_vozilo == id);
    }
}