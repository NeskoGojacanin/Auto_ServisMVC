
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

public class DiosController : Controller
{
    private readonly Auto_Servis_context _context;

    public DiosController(Auto_Servis_context context)
    {
        _context = context;
    }

    // GET: DIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Dio.ToListAsync());
    }

    // GET: DIOS/Details/5
    public async Task<IActionResult> Details(int? id_dio)
    {
        if (id_dio == null)
        {
            return NotFound();
        }

        var dio = await _context.Dio
            .FirstOrDefaultAsync(m => m.id_dio == id_dio);
        if (dio == null)
        {
            return NotFound();
        }

        return View(dio);
    }

    // GET: DIOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DIOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_dio,naziv,proizvodjac,cijena,kolicina_na_stanju,id_dobavljac,Dobavljac")] Dio dio)
    {
        if (ModelState.IsValid)
        {
            _context.Add(dio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(dio);
    }

    // GET: DIOS/Edit/5
    public async Task<IActionResult> Edit(int? id_dio)
    {
        if (id_dio == null)
        {
            return NotFound();
        }

        var dio = await _context.Dio.FindAsync(id_dio);
        if (dio == null)
        {
            return NotFound();
        }
        return View(dio);
    }

    // POST: DIOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id_dio, [Bind("id_dio,naziv,proizvodjac,cijena,kolicina_na_stanju,id_dobavljac,Dobavljac")] Dio dio)
    {
        if (id_dio != dio.id_dio)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(dio);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DioExists(dio.id_dio))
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
        return View(dio);
    }

    // GET: DIOS/Delete/5
    public async Task<IActionResult> Delete(int? id_dio)
    {
        if (id_dio == null)
        {
            return NotFound();
        }

        var dio = await _context.Dio
            .FirstOrDefaultAsync(m => m.id_dio == id_dio);
        if (dio == null)
        {
            return NotFound();
        }

        return View(dio);
    }

    // POST: DIOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id_dio)
    {
        var dio = await _context.Dio.FindAsync(id_dio);
        if (dio != null)
        {
            _context.Dio.Remove(dio);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DioExists(int? id_dio)
    {
        return _context.Dio.Any(e => e.id_dio == id_dio);
    }
}
