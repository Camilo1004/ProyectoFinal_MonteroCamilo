using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MonteroCamilo.Data;
using ProyectoFinal_MonteroCamilo.Models;

namespace ProyectoFinal_MonteroCamilo.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class PeriodosController : Controller
{
    private readonly ApplicationDbContext _db;
    public PeriodosController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Periodos.OrderByDescending(p => p.InicioMatricula).ToListAsync());

    public IActionResult Create()
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        return View(new PeriodoMatricula
        {
            InicioMatricula = hoy,
            CierreMatricula = hoy.AddDays(14),
            InicioRetiro = hoy.AddDays(15),
            CierreRetiro = hoy.AddDays(30)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nombre,InicioMatricula,CierreMatricula,InicioRetiro,CierreRetiro")] PeriodoMatricula periodo)
    {
        if (!ModelState.IsValid) return View(periodo);

        periodo.Nombre = periodo.Nombre.Trim();
        if (await _db.Periodos.AnyAsync(p => p.Nombre == periodo.Nombre))
        {
            ModelState.AddModelError(nameof(PeriodoMatricula.Nombre), "Ya existe un periodo con ese nombre.");
            return View(periodo);
        }

        _db.Periodos.Add(periodo);
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Periodo creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var periodo = await _db.Periodos.FindAsync(id);
        return periodo == null ? NotFound() : View(periodo);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Nombre,InicioMatricula,CierreMatricula,InicioRetiro,CierreRetiro")] PeriodoMatricula form)
    {
        if (id != form.Id) return NotFound();
        if (!ModelState.IsValid) return View(form);

        var periodo = await _db.Periodos.FindAsync(id);
        if (periodo == null) return NotFound();

        var nombre = form.Nombre.Trim();
        if (await _db.Periodos.AnyAsync(p => p.Nombre == nombre && p.Id != id))
        {
            ModelState.AddModelError(nameof(PeriodoMatricula.Nombre), "Ya existe un periodo con ese nombre.");
            return View(form);
        }

        periodo.Nombre = nombre;
        periodo.InicioMatricula = form.InicioMatricula;
        periodo.CierreMatricula = form.CierreMatricula;
        periodo.InicioRetiro = form.InicioRetiro;
        periodo.CierreRetiro = form.CierreRetiro;
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Periodo actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}