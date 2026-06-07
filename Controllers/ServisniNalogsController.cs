
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class ServisniNalogsController : Controller
{
    private readonly Auto_Servis_context _context;

    public ServisniNalogsController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: SERVISNINALOGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ServisniNalog.ToListAsync());
    }

    // GET: SERVISNINALOGS/Details/5
    public async Task<IActionResult> Details(int? id_nalog)
    {
        if (id_nalog == null)
        {
            return NotFound();
        }

        var servisninalog = await _context.ServisniNalog
            .FirstOrDefaultAsync(m => m.id_nalog == id_nalog);
        if (servisninalog == null)
        {
            return NotFound();
        }

        return View(servisninalog);
    }

    // GET: SERVISNINALOGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SERVISNINALOGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_nalog,datum_otvaranja,datum_zatvaranja,opis_kvara,cijena,prioritet,status,id_vozilo,id_zaposleni,id_termin,Vozilo,Zaposleni,Termin,Racun,NalogUsluge,UgradjeniDjelovi,OcjeneKomentari,Iznajmljivanja")] ServisniNalog servisninalog)
    {
        if (ModelState.IsValid)
        {
            _context.Add(servisninalog);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(servisninalog);
    }

    // GET: SERVISNINALOGS/Edit/5
    public async Task<IActionResult> Edit(int? id_nalog)
    {
        if (id_nalog == null)
        {
            return NotFound();
        }

        var servisninalog = await _context.ServisniNalog.FindAsync(id_nalog);
        if (servisninalog == null)
        {
            return NotFound();
        }
        return View(servisninalog);
    }

    // POST: SERVISNINALOGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_nalog, [Bind("id_nalog,datum_otvaranja,datum_zatvaranja,opis_kvara,cijena,prioritet,status,id_vozilo,id_zaposleni,id_termin,Vozilo,Zaposleni,Termin,Racun,NalogUsluge,UgradjeniDjelovi,OcjeneKomentari,Iznajmljivanja")] ServisniNalog servisninalog)
    {
        if (id_nalog != servisninalog.id_nalog)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(servisninalog);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServisniNalogExists(servisninalog.id_nalog))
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
        return View(servisninalog);
    }

    // GET: SERVISNINALOGS/Delete/5
    public async Task<IActionResult> Delete(int? id_nalog)
    {
        if (id_nalog == null)
        {
            return NotFound();
        }

        var servisninalog = await _context.ServisniNalog
            .FirstOrDefaultAsync(m => m.id_nalog == id_nalog);
        if (servisninalog == null)
        {
            return NotFound();
        }

        return View(servisninalog);
    }

    // POST: SERVISNINALOGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_nalog)
    {
        var servisninalog = await _context.ServisniNalog.FindAsync(id_nalog);
        if (servisninalog != null)
        {
            _context.ServisniNalog.Remove(servisninalog);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ServisniNalogExists(int? id_nalog)
    {
        return _context.ServisniNalog.Any(e => e.id_nalog == id_nalog);
    }
}
