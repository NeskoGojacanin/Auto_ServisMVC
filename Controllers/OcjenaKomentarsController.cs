
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class OcjenaKomentarsController : Controller
{
    private readonly Auto_Servis_context _context;

    public OcjenaKomentarsController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: OCJENAKOMENTARS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.OcjenaKomentar.ToListAsync());
    }

    // GET: OCJENAKOMENTARS/Details/5
    public async Task<IActionResult> Details(int? id_ocjena)
    {
        if (id_ocjena == null)
        {
            return NotFound();
        }

        var ocjenakomentar = await _context.OcjenaKomentar
            .FirstOrDefaultAsync(m => m.id_ocjena == id_ocjena);
        if (ocjenakomentar == null)
        {
            return NotFound();
        }

        return View(ocjenakomentar);
    }

    // GET: OCJENAKOMENTARS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: OCJENAKOMENTARS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_ocjena,ocjena,komentar,datum,id_klijent,id_nalog,Klijent,ServisniNalog")] OcjenaKomentar ocjenakomentar)
    {
        if (ModelState.IsValid)
        {
            _context.Add(ocjenakomentar);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(ocjenakomentar);
    }

    // GET: OCJENAKOMENTARS/Edit/5
    public async Task<IActionResult> Edit(int? id_ocjena)
    {
        if (id_ocjena == null)
        {
            return NotFound();
        }

        var ocjenakomentar = await _context.OcjenaKomentar.FindAsync(id_ocjena);
        if (ocjenakomentar == null)
        {
            return NotFound();
        }
        return View(ocjenakomentar);
    }

    // POST: OCJENAKOMENTARS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_ocjena, [Bind("id_ocjena,ocjena,komentar,datum,id_klijent,id_nalog,Klijent,ServisniNalog")] OcjenaKomentar ocjenakomentar)
    {
        if (id_ocjena != ocjenakomentar.id_ocjena)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(ocjenakomentar);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OcjenaKomentarExists(ocjenakomentar.id_ocjena))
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
        return View(ocjenakomentar);
    }

    // GET: OCJENAKOMENTARS/Delete/5
    public async Task<IActionResult> Delete(int? id_ocjena)
    {
        if (id_ocjena == null)
        {
            return NotFound();
        }

        var ocjenakomentar = await _context.OcjenaKomentar
            .FirstOrDefaultAsync(m => m.id_ocjena == id_ocjena);
        if (ocjenakomentar == null)
        {
            return NotFound();
        }

        return View(ocjenakomentar);
    }

    // POST: OCJENAKOMENTARS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_ocjena)
    {
        var ocjenakomentar = await _context.OcjenaKomentar.FindAsync(id_ocjena);
        if (ocjenakomentar != null)
        {
            _context.OcjenaKomentar.Remove(ocjenakomentar);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool OcjenaKomentarExists(int? id_ocjena)
    {
        return _context.OcjenaKomentar.Any(e => e.id_ocjena == id_ocjena);
    }
}
