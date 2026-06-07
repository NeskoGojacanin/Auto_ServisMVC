
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class ZamjenskoVoziloesController : Controller
{
    private readonly Auto_Servis_context _context;

    public ZamjenskoVoziloesController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: ZAMJENSKOVOZILOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ZamjenskoVozilo.ToListAsync());
    }

    // GET: ZAMJENSKOVOZILOS/Details/5
    public async Task<IActionResult> Details(int? id_zamjensko_vozilo)
    {
        if (id_zamjensko_vozilo == null)
        {
            return NotFound();
        }

        var zamjenskovozilo = await _context.ZamjenskoVozilo
            .FirstOrDefaultAsync(m => m.id_zamjensko_vozilo == id_zamjensko_vozilo);
        if (zamjenskovozilo == null)
        {
            return NotFound();
        }

        return View(zamjenskovozilo);
    }

    // GET: ZAMJENSKOVOZILOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ZAMJENSKOVOZILOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_zamjensko_vozilo,marka,model,registracija,status,Iznajmljivanja")] ZamjenskoVozilo zamjenskovozilo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(zamjenskovozilo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(zamjenskovozilo);
    }

    // GET: ZAMJENSKOVOZILOS/Edit/5
    public async Task<IActionResult> Edit(int? id_zamjensko_vozilo)
    {
        if (id_zamjensko_vozilo == null)
        {
            return NotFound();
        }

        var zamjenskovozilo = await _context.ZamjenskoVozilo.FindAsync(id_zamjensko_vozilo);
        if (zamjenskovozilo == null)
        {
            return NotFound();
        }
        return View(zamjenskovozilo);
    }

    // POST: ZAMJENSKOVOZILOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_zamjensko_vozilo, [Bind("id_zamjensko_vozilo,marka,model,registracija,status,Iznajmljivanja")] ZamjenskoVozilo zamjenskovozilo)
    {
        if (id_zamjensko_vozilo != zamjenskovozilo.id_zamjensko_vozilo)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(zamjenskovozilo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ZamjenskoVoziloExists(zamjenskovozilo.id_zamjensko_vozilo))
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
        return View(zamjenskovozilo);
    }

    // GET: ZAMJENSKOVOZILOS/Delete/5
    public async Task<IActionResult> Delete(int? id_zamjensko_vozilo)
    {
        if (id_zamjensko_vozilo == null)
        {
            return NotFound();
        }

        var zamjenskovozilo = await _context.ZamjenskoVozilo
            .FirstOrDefaultAsync(m => m.id_zamjensko_vozilo == id_zamjensko_vozilo);
        if (zamjenskovozilo == null)
        {
            return NotFound();
        }

        return View(zamjenskovozilo);
    }

    // POST: ZAMJENSKOVOZILOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_zamjensko_vozilo)
    {
        var zamjenskovozilo = await _context.ZamjenskoVozilo.FindAsync(id_zamjensko_vozilo);
        if (zamjenskovozilo != null)
        {
            _context.ZamjenskoVozilo.Remove(zamjenskovozilo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ZamjenskoVoziloExists(int? id_zamjensko_vozilo)
    {
        return _context.ZamjenskoVozilo.Any(e => e.id_zamjensko_vozilo == id_zamjensko_vozilo);
    }
}
