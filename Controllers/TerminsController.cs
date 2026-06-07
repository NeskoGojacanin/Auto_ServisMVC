
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class TerminsController : Controller
{
    private readonly Auto_Servis_context _context;

    public TerminsController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: TERMINS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Termin.ToListAsync());
    }

    // GET: TERMINS/Details/5
    public async Task<IActionResult> Details(int? id_termin)
    {
        if (id_termin == null)
        {
            return NotFound();
        }

        var termin = await _context.Termin
            .FirstOrDefaultAsync(m => m.id_termin == id_termin);
        if (termin == null)
        {
            return NotFound();
        }

        return View(termin);
    }

    // GET: TERMINS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TERMINS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_termin,datum,vrijeme,status_termina,id_vozilo,Vozilo,ServisniNalozi")] Termin termin)
    {
        if (ModelState.IsValid)
        {
            _context.Add(termin);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(termin);
    }

    // GET: TERMINS/Edit/5
    public async Task<IActionResult> Edit(int? id_termin)
    {
        if (id_termin == null)
        {
            return NotFound();
        }

        var termin = await _context.Termin.FindAsync(id_termin);
        if (termin == null)
        {
            return NotFound();
        }
        return View(termin);
    }

    // POST: TERMINS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_termin, [Bind("id_termin,datum,vrijeme,status_termina,id_vozilo,Vozilo,ServisniNalozi")] Termin termin)
    {
        if (id_termin != termin.id_termin)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(termin);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TerminExists(termin.id_termin))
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
        return View(termin);
    }

    // GET: TERMINS/Delete/5
    public async Task<IActionResult> Delete(int? id_termin)
    {
        if (id_termin == null)
        {
            return NotFound();
        }

        var termin = await _context.Termin
            .FirstOrDefaultAsync(m => m.id_termin == id_termin);
        if (termin == null)
        {
            return NotFound();
        }

        return View(termin);
    }

    // POST: TERMINS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_termin)
    {
        var termin = await _context.Termin.FindAsync(id_termin);
        if (termin != null)
        {
            _context.Termin.Remove(termin);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TerminExists(int? id_termin)
    {
        return _context.Termin.Any(e => e.id_termin == id_termin);
    }
}
