
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class IznajmljivanjeZamjenskogVozilasController : Controller
{
    private readonly Auto_Servis_context _context;

    public IznajmljivanjeZamjenskogVozilasController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: IZNAJMLJIVANJEZAMJENSKOGVOZILAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.IznajmljivanjeZamjenskogVozila.ToListAsync());
    }

    // GET: IZNAJMLJIVANJEZAMJENSKOGVOZILAS/Details/5
    public async Task<IActionResult> Details(int? id_iznajmljivanje)
    {
        if (id_iznajmljivanje == null)
        {
            return NotFound();
        }

        var iznajmljivanjezamjenskogvozila = await _context.IznajmljivanjeZamjenskogVozila
            .FirstOrDefaultAsync(m => m.id_iznajmljivanje == id_iznajmljivanje);
        if (iznajmljivanjezamjenskogvozila == null)
        {
            return NotFound();
        }

        return View(iznajmljivanjezamjenskogvozila);
    }

    // GET: IZNAJMLJIVANJEZAMJENSKOGVOZILAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: IZNAJMLJIVANJEZAMJENSKOGVOZILAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_iznajmljivanje,datum_preuzimanja,datum_vracanja,id_zamjensko_vozilo,id_klijent,id_nalog,ZamjenskoVozilo,Klijent,ServisniNalog")] IznajmljivanjeZamjenskogVozila iznajmljivanjezamjenskogvozila)
    {
        if (ModelState.IsValid)
        {
            _context.Add(iznajmljivanjezamjenskogvozila);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(iznajmljivanjezamjenskogvozila);
    }

    // GET: IZNAJMLJIVANJEZAMJENSKOGVOZILAS/Edit/5
    public async Task<IActionResult> Edit(int? id_iznajmljivanje)
    {
        if (id_iznajmljivanje == null)
        {
            return NotFound();
        }

        var iznajmljivanjezamjenskogvozila = await _context.IznajmljivanjeZamjenskogVozila.FindAsync(id_iznajmljivanje);
        if (iznajmljivanjezamjenskogvozila == null)
        {
            return NotFound();
        }
        return View(iznajmljivanjezamjenskogvozila);
    }

    // POST: IZNAJMLJIVANJEZAMJENSKOGVOZILAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_iznajmljivanje, [Bind("id_iznajmljivanje,datum_preuzimanja,datum_vracanja,id_zamjensko_vozilo,id_klijent,id_nalog,ZamjenskoVozilo,Klijent,ServisniNalog")] IznajmljivanjeZamjenskogVozila iznajmljivanjezamjenskogvozila)
    {
        if (id_iznajmljivanje != iznajmljivanjezamjenskogvozila.id_iznajmljivanje)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(iznajmljivanjezamjenskogvozila);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IznajmljivanjeZamjenskogVozilaExists(iznajmljivanjezamjenskogvozila.id_iznajmljivanje))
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
        return View(iznajmljivanjezamjenskogvozila);
    }

    // GET: IZNAJMLJIVANJEZAMJENSKOGVOZILAS/Delete/5
    public async Task<IActionResult> Delete(int? id_iznajmljivanje)
    {
        if (id_iznajmljivanje == null)
        {
            return NotFound();
        }

        var iznajmljivanjezamjenskogvozila = await _context.IznajmljivanjeZamjenskogVozila
            .FirstOrDefaultAsync(m => m.id_iznajmljivanje == id_iznajmljivanje);
        if (iznajmljivanjezamjenskogvozila == null)
        {
            return NotFound();
        }

        return View(iznajmljivanjezamjenskogvozila);
    }

    // POST: IZNAJMLJIVANJEZAMJENSKOGVOZILAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_iznajmljivanje)
    {
        var iznajmljivanjezamjenskogvozila = await _context.IznajmljivanjeZamjenskogVozila.FindAsync(id_iznajmljivanje);
        if (iznajmljivanjezamjenskogvozila != null)
        {
            _context.IznajmljivanjeZamjenskogVozila.Remove(iznajmljivanjezamjenskogvozila);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool IznajmljivanjeZamjenskogVozilaExists(int? id_iznajmljivanje)
    {
        return _context.IznajmljivanjeZamjenskogVozila.Any(e => e.id_iznajmljivanje == id_iznajmljivanje);
    }
}
