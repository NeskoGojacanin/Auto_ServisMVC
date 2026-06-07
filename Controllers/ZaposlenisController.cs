
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class ZaposlenisController : Controller
{
    private readonly Auto_Servis_context _context;

    public ZaposlenisController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: ZAPOSLENIS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Zaposleni.ToListAsync());
    }

    // GET: ZAPOSLENIS/Details/5
    public async Task<IActionResult> Details(int? id_zaposleni)
    {
        if (id_zaposleni == null)
        {
            return NotFound();
        }

        var zaposleni = await _context.Zaposleni
            .FirstOrDefaultAsync(m => m.id_zaposleni == id_zaposleni);
        if (zaposleni == null)
        {
            return NotFound();
        }

        return View(zaposleni);
    }

    // GET: ZAPOSLENIS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ZAPOSLENIS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_zaposleni,ime,prezime,telefon,email,datum_zaposlenja,plata,tip_zaposlenog,ServisniNalozi")] Zaposleni zaposleni)
    {
        if (ModelState.IsValid)
        {
            _context.Add(zaposleni);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(zaposleni);
    }

    // GET: ZAPOSLENIS/Edit/5
    public async Task<IActionResult> Edit(int? id_zaposleni)
    {
        if (id_zaposleni == null)
        {
            return NotFound();
        }

        var zaposleni = await _context.Zaposleni.FindAsync(id_zaposleni);
        if (zaposleni == null)
        {
            return NotFound();
        }
        return View(zaposleni);
    }

    // POST: ZAPOSLENIS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_zaposleni, [Bind("id_zaposleni,ime,prezime,telefon,email,datum_zaposlenja,plata,tip_zaposlenog,ServisniNalozi")] Zaposleni zaposleni)
    {
        if (id_zaposleni != zaposleni.id_zaposleni)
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
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(zaposleni);
    }

    // GET: ZAPOSLENIS/Delete/5
    public async Task<IActionResult> Delete(int? id_zaposleni)
    {
        if (id_zaposleni == null)
        {
            return NotFound();
        }

        var zaposleni = await _context.Zaposleni
            .FirstOrDefaultAsync(m => m.id_zaposleni == id_zaposleni);
        if (zaposleni == null)
        {
            return NotFound();
        }

        return View(zaposleni);
    }

    // POST: ZAPOSLENIS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_zaposleni)
    {
        var zaposleni = await _context.Zaposleni.FindAsync(id_zaposleni);
        if (zaposleni != null)
        {
            _context.Zaposleni.Remove(zaposleni);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ZaposleniExists(int? id_zaposleni)
    {
        return _context.Zaposleni.Any(e => e.id_zaposleni == id_zaposleni);
    }
}
