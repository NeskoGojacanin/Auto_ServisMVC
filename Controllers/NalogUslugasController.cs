using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;


using Microsoft.AspNetCore.Authorization;
[Authorize]

public class NalogUslugasController : Controller
{
    private readonly Auto_Servis_context _context;

    public NalogUslugasController(Auto_Servis_context context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.NalogUsluga.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nalogusluga = await _context.NalogUsluga
            .FirstOrDefaultAsync(m => m.id_nalog == id);

        if (nalogusluga == null)
        {
            return NotFound();
        }

        return View(nalogusluga);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_nalog,id_usluga,kolicina")] NalogUsluga nalogusluga)
    {
        if (ModelState.IsValid)
        {
            _context.Add(nalogusluga);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(nalogusluga);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nalogusluga = await _context.NalogUsluga
            .FirstOrDefaultAsync(m => m.id_nalog == id);

        if (nalogusluga == null)
        {
            return NotFound();
        }

        return View(nalogusluga);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_nalog,id_usluga,kolicina")] NalogUsluga nalogusluga)
    {
        if (id != nalogusluga.id_nalog)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _context.Update(nalogusluga);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(nalogusluga);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nalogusluga = await _context.NalogUsluga
            .FirstOrDefaultAsync(m => m.id_nalog == id);

        if (nalogusluga == null)
        {
            return NotFound();
        }

        return View(nalogusluga);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var nalogusluga = await _context.NalogUsluga
            .FirstOrDefaultAsync(m => m.id_nalog == id);

        if (nalogusluga != null)
        {
            _context.NalogUsluga.Remove(nalogusluga);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}