
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class UslugasController : Controller
{
    private readonly Auto_Servis_context _context;

    public UslugasController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: USLUGAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Usluga.ToListAsync());
    }

    // GET: USLUGAS/Details/5
    public async Task<IActionResult> Details(int? id_usluga)
    {
        if (id_usluga == null)
        {
            return NotFound();
        }

        var usluga = await _context.Usluga
            .FirstOrDefaultAsync(m => m.id_usluga == id_usluga);
        if (usluga == null)
        {
            return NotFound();
        }

        return View(usluga);
    }

    // GET: USLUGAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: USLUGAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_usluga,naziv,opis,cijena,trajanje")] Usluga usluga)
    {
        if (ModelState.IsValid)
        {
            _context.Add(usluga);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(usluga);
    }

    // GET: USLUGAS/Edit/5
    public async Task<IActionResult> Edit(int? id_usluga)
    {
        if (id_usluga == null)
        {
            return NotFound();
        }

        var usluga = await _context.Usluga.FindAsync(id_usluga);
        if (usluga == null)
        {
            return NotFound();
        }
        return View(usluga);
    }

    // POST: USLUGAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_usluga, [Bind("id_usluga,naziv,opis,cijena,trajanje")] Usluga usluga)
    {
        if (id_usluga != usluga.id_usluga)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(usluga);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UslugaExists(usluga.id_usluga))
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
        return View(usluga);
    }

    // GET: USLUGAS/Delete/5
    public async Task<IActionResult> Delete(int? id_usluga)
    {
        if (id_usluga == null)
        {
            return NotFound();
        }

        var usluga = await _context.Usluga
            .FirstOrDefaultAsync(m => m.id_usluga == id_usluga);
        if (usluga == null)
        {
            return NotFound();
        }

        return View(usluga);
    }

    // POST: USLUGAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_usluga)
    {
        var usluga = await _context.Usluga.FindAsync(id_usluga);
        if (usluga != null)
        {
            _context.Usluga.Remove(usluga);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool UslugaExists(int? id_usluga)
    {
        return _context.Usluga.Any(e => e.id_usluga == id_usluga);
    }
}
