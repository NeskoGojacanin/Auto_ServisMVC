
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class RacunsController : Controller
{
    private readonly Auto_Servis_context _context;

    public RacunsController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: RACUNS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Racun.ToListAsync());
    }

    // GET: RACUNS/Details/5
    public async Task<IActionResult> Details(int? id_racun)
    {
        if (id_racun == null)
        {
            return NotFound();
        }

        var racun = await _context.Racun
            .FirstOrDefaultAsync(m => m.id_racun == id_racun);
        if (racun == null)
        {
            return NotFound();
        }

        return View(racun);
    }

    // GET: RACUNS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: RACUNS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_racun,datum_izdavanja,ukupan_iznos,nacin_placanja,placen,id_nalog,ServisniNalog")] Racun racun)
    {
        if (ModelState.IsValid)
        {
            _context.Add(racun);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(racun);
    }

    // GET: RACUNS/Edit/5
    public async Task<IActionResult> Edit(int? id_racun)
    {
        if (id_racun == null)
        {
            return NotFound();
        }

        var racun = await _context.Racun.FindAsync(id_racun);
        if (racun == null)
        {
            return NotFound();
        }
        return View(racun);
    }

    // POST: RACUNS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_racun, [Bind("id_racun,datum_izdavanja,ukupan_iznos,nacin_placanja,placen,id_nalog,ServisniNalog")] Racun racun)
    {
        if (id_racun != racun.id_racun)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(racun);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RacunExists(racun.id_racun))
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
        return View(racun);
    }

    // GET: RACUNS/Delete/5
    public async Task<IActionResult> Delete(int? id_racun)
    {
        if (id_racun == null)
        {
            return NotFound();
        }

        var racun = await _context.Racun
            .FirstOrDefaultAsync(m => m.id_racun == id_racun);
        if (racun == null)
        {
            return NotFound();
        }

        return View(racun);
    }

    // POST: RACUNS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_racun)
    {
        var racun = await _context.Racun.FindAsync(id_racun);
        if (racun != null)
        {
            _context.Racun.Remove(racun);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool RacunExists(int? id_racun)
    {
        return _context.Racun.Any(e => e.id_racun == id_racun);
    }
}
