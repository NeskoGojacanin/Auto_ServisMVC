using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Auto_ServisMVC.Models;

using Microsoft.AspNetCore.Authorization;
[Authorize]


public class DiosController : Controller
{
    private readonly Auto_Servis_context _context;

    public DiosController(Auto_Servis_context context)
    {
        _context = context;
    }

    //PRETRAGA PO NAZIVU DIJELA
    public async Task<IActionResult> Index(string naziv)
    {
        var djelovi = _context.Dio.AsQueryable();

        if (!string.IsNullOrEmpty(naziv))
        {
            djelovi = djelovi.Where(d => d.naziv.Contains(naziv));
        }

        return View(await djelovi.ToListAsync());
    
    
    }
    
    
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dio = await _context.Dio
            .FirstOrDefaultAsync(m => m.id_dio == id);

        if (dio == null)
        {
            return NotFound();
        }

        return View(dio);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_dio,naziv,proizvodjac,cijena,kolicina_na_stanju,id_dobavljac")] Dio dio)
    {
        if (ModelState.IsValid)
        {
            _context.Add(dio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(dio);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dio = await _context.Dio.FindAsync(id);

        if (dio == null)
        {
            return NotFound();
        }

        return View(dio);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_dio,naziv,proizvodjac,cijena,kolicina_na_stanju,id_dobavljac")] Dio dio)
    {
        if (id != dio.id_dio)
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

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(dio);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dio = await _context.Dio
            .FirstOrDefaultAsync(m => m.id_dio == id);

        if (dio == null)
        {
            return NotFound();
        }

        return View(dio);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dio = await _context.Dio.FindAsync(id);

        if (dio != null)
        {
            _context.Dio.Remove(dio);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool DioExists(int id)
    {
        return _context.Dio.Any(e => e.id_dio == id);
    }
}