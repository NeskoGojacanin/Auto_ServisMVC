
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class DobavljacsController : Controller
{
    private readonly Auto_Servis_context _context;

    public DobavljacsController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: DOBAVLJACS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Dobavljac.ToListAsync());
    }

    // GET: DOBAVLJACS/Details/5
    public async Task<IActionResult> Details(int? id_dobavljac)
    {
        if (id_dobavljac == null)
        {
            return NotFound();
        }

        var dobavljac = await _context.Dobavljac
            .FirstOrDefaultAsync(m => m.id_dobavljac == id_dobavljac);
        if (dobavljac == null)
        {
            return NotFound();
        }

        return View(dobavljac);
    }

    // GET: DOBAVLJACS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DOBAVLJACS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_dobavljac,naziv,telefon,email")] Dobavljac dobavljac)
    {
        if (ModelState.IsValid)
        {
            _context.Add(dobavljac);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(dobavljac);
    }

    // GET: DOBAVLJACS/Edit/5
    public async Task<IActionResult> Edit(int? id_dobavljac)
    {
        if (id_dobavljac == null)
        {
            return NotFound();
        }

        var dobavljac = await _context.Dobavljac.FindAsync(id_dobavljac);
        if (dobavljac == null)
        {
            return NotFound();
        }
        return View(dobavljac);
    }

    // POST: DOBAVLJACS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_dobavljac, [Bind("id_dobavljac,naziv,telefon,email")] Dobavljac dobavljac)
    {
        if (id_dobavljac != dobavljac.id_dobavljac)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(dobavljac);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DobavljacExists(dobavljac.id_dobavljac))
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
        return View(dobavljac);
    }

    // GET: DOBAVLJACS/Delete/5
    public async Task<IActionResult> Delete(int? id_dobavljac)
    {
        if (id_dobavljac == null)
        {
            return NotFound();
        }

        var dobavljac = await _context.Dobavljac
            .FirstOrDefaultAsync(m => m.id_dobavljac == id_dobavljac);
        if (dobavljac == null)
        {
            return NotFound();
        }

        return View(dobavljac);
    }

    // POST: DOBAVLJACS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_dobavljac)
    {
        var dobavljac = await _context.Dobavljac.FindAsync(id_dobavljac);
        if (dobavljac != null)
        {
            _context.Dobavljac.Remove(dobavljac);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DobavljacExists(int? id_dobavljac)
    {
        return _context.Dobavljac.Any(e => e.id_dobavljac == id_dobavljac);
    }
}
