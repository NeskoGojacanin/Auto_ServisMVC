
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class KlijentsController : Controller
{
    private readonly Auto_Servis_context _context;

    public KlijentsController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: KLIJENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Klijent.ToListAsync());
    }

    // GET: KLIJENTS/Details/5
    public async Task<IActionResult> Details(int? id_klijent)
    {
        if (id_klijent == null)
        {
            return NotFound();
        }

        var klijent = await _context.Klijent
            .FirstOrDefaultAsync(m => m.id_klijent == id_klijent);
        if (klijent == null)
        {
            return NotFound();
        }

        return View(klijent);
    }

    // GET: KLIJENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: KLIJENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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

    // GET: KLIJENTS/Edit/5
    public async Task<IActionResult> Edit(int? id_klijent)
    {
        if (id_klijent == null)
        {
            return NotFound();
        }

        var klijent = await _context.Klijent.FindAsync(id_klijent);
        if (klijent == null)
        {
            return NotFound();
        }
        return View(klijent);
    }

    // POST: KLIJENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_klijent, [Bind("id_klijent,ime,prezime,telefon,adresa,id_korisnik")] Klijent klijent)
    {
        if (id_klijent != klijent.id_klijent)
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
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(klijent);
    }

    // GET: KLIJENTS/Delete/5
    public async Task<IActionResult> Delete(int? id_klijent)
    {
        if (id_klijent == null)
        {
            return NotFound();
        }

        var klijent = await _context.Klijent
            .FirstOrDefaultAsync(m => m.id_klijent == id_klijent);
        if (klijent == null)
        {
            return NotFound();
        }

        return View(klijent);
    }

    // POST: KLIJENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_klijent)
    {
        var klijent = await _context.Klijent.FindAsync(id_klijent);
        if (klijent != null)
        {
            _context.Klijent.Remove(klijent);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool KlijentExists(int? id_klijent)
    {
        return _context.Klijent.Any(e => e.id_klijent == id_klijent);
    }
}
