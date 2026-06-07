
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class VoziloesController : Controller
{
    private readonly Auto_Servis_context _context;

    public VoziloesController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: VOZILOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Vozilo.ToListAsync());
    }

    // GET: VOZILOS/Details/5
    public async Task<IActionResult> Details(int? id_vozilo)
    {
        if (id_vozilo == null)
        {
            return NotFound();
        }

        var vozilo = await _context.Vozilo
            .FirstOrDefaultAsync(m => m.id_vozilo == id_vozilo);
        if (vozilo == null)
        {
            return NotFound();
        }

        return View(vozilo);
    }

    // GET: VOZILOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VOZILOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_vozilo,marka,model,godiste,tablice,broj_sasije,kilometraza,id_klijent,Klijent")] Vozilo vozilo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(vozilo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(vozilo);
    }

    // GET: VOZILOS/Edit/5
    public async Task<IActionResult> Edit(int? id_vozilo)
    {
        if (id_vozilo == null)
        {
            return NotFound();
        }

        var vozilo = await _context.Vozilo.FindAsync(id_vozilo);
        if (vozilo == null)
        {
            return NotFound();
        }
        return View(vozilo);
    }

    // POST: VOZILOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_vozilo, [Bind("id_vozilo,marka,model,godiste,tablice,broj_sasije,kilometraza,id_klijent,Klijent")] Vozilo vozilo)
    {
        if (id_vozilo != vozilo.id_vozilo)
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
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(vozilo);
    }

    // GET: VOZILOS/Delete/5
    public async Task<IActionResult> Delete(int? id_vozilo)
    {
        if (id_vozilo == null)
        {
            return NotFound();
        }

        var vozilo = await _context.Vozilo
            .FirstOrDefaultAsync(m => m.id_vozilo == id_vozilo);
        if (vozilo == null)
        {
            return NotFound();
        }

        return View(vozilo);
    }

    // POST: VOZILOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_vozilo)
    {
        var vozilo = await _context.Vozilo.FindAsync(id_vozilo);
        if (vozilo != null)
        {
            _context.Vozilo.Remove(vozilo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VoziloExists(int? id_vozilo)
    {
        return _context.Vozilo.Any(e => e.id_vozilo == id_vozilo);
    }
}
