using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MonteroCamilo.Data;
using ProyectoFinal_MonteroCamilo.Models;
using ProyectoFinal_MonteroCamilo.ViewModels;

namespace ProyectoFinal_MonteroCamilo.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class OfertasController : Controller
{
    private readonly ApplicationDbContext _db;
    public OfertasController(ApplicationDbContext db) => _db = db;

    private async Task<List<SelectListItem>> ListaPeriodos() =>
        await _db.Periodos.OrderByDescending(p => p.InicioMatricula)
            .Select(p => new SelectListItem(p.Nombre, p.Id.ToString())).ToListAsync();

    public async Task<IActionResult> Index(int? periodoId)
    {
        var query = _db.OfertasCurso
            .Include(o => o.Curso).Include(o => o.Docente)
            .Include(o => o.PeriodoMatricula).Include(o => o.Matriculas)
            .AsQueryable();
        if (periodoId.HasValue) query = query.Where(o => o.PeriodoMatriculaId == periodoId);

        ViewData["Periodos"] = await ListaPeriodos();
        ViewData["periodoId"] = periodoId;
        return View(await query.OrderBy(o => o.Curso!.Codigo).ToListAsync());
    }

    private async Task CargarListas(OfertaFormViewModel vm)
    {
        vm.Periodos = await ListaPeriodos();
        vm.Cursos = await _db.Cursos.Where(c => c.Activo).OrderBy(c => c.Codigo)
            .Select(c => new SelectListItem(c.Codigo + " - " + c.Nombre, c.Id.ToString())).ToListAsync();
        vm.Docentes = await _db.Docentes.Where(d => d.Activo).OrderBy(d => d.Nombre)
            .Select(d => new SelectListItem(d.Nombre, d.Id.ToString())).ToListAsync();
        vm.Dias = Enum.GetValues<DiaSemana>()
            .Select(d => new SelectListItem(d.Nombre(), d.ToString())).ToList();
    }

    // Reglas de negocio compartidas por Create y Edit
    private async Task ValidarReglas(OfertaFormViewModel vm)
    {
        if (!ModelState.IsValid) return;

        if (await _db.OfertasCurso.AnyAsync(o => o.Id != vm.Id
                && o.CursoId == vm.CursoId && o.PeriodoMatriculaId == vm.PeriodoMatriculaId))
            ModelState.AddModelError(nameof(vm.CursoId), "Este curso ya está ofertado en el periodo seleccionado.");

        var choque = await _db.OfertasCurso.Include(o => o.Curso)
            .Where(o => o.Id != vm.Id && o.Activa
                && o.PeriodoMatriculaId == vm.PeriodoMatriculaId
                && o.DocenteId == vm.DocenteId
                && o.Dia == vm.Dia
                && o.HoraInicio < vm.HoraFin && vm.HoraInicio < o.HoraFin)
            .FirstOrDefaultAsync();
        if (choque != null)
            ModelState.AddModelError(nameof(vm.DocenteId),
                $"El docente ya tiene el curso {choque.Curso!.Codigo} en ese horario "
                + $"({choque.Dia.Nombre()} {choque.HoraInicio:HH\\:mm}-{choque.HoraFin:HH\\:mm}).");

        if (vm.Id != 0)
        {
            var matriculados = await _db.Matriculas.CountAsync(m => m.OfertaCursoId == vm.Id);
            if (vm.CupoMaximo < matriculados)
                ModelState.AddModelError(nameof(vm.CupoMaximo),
                    $"Ya hay {matriculados} estudiantes matriculados; el cupo no puede ser menor.");
        }
    }

    public async Task<IActionResult> Create()
    {
        var vm = new OfertaFormViewModel();
        await CargarListas(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OfertaFormViewModel vm)
    {
        await ValidarReglas(vm);
        if (!ModelState.IsValid)
        {
            await CargarListas(vm);
            return View(vm);
        }

        _db.OfertasCurso.Add(new OfertaCurso
        {
            PeriodoMatriculaId = vm.PeriodoMatriculaId!.Value,
            CursoId = vm.CursoId!.Value,
            DocenteId = vm.DocenteId!.Value,
            Aula = vm.Aula.Trim(),
            Dia = vm.Dia,
            HoraInicio = vm.HoraInicio,
            HoraFin = vm.HoraFin,
            CupoMaximo = vm.CupoMaximo,
            Activa = true
        });
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Curso ofertado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var o = await _db.OfertasCurso.FindAsync(id);
        if (o == null) return NotFound();

        var vm = new OfertaFormViewModel
        {
            Id = o.Id,
            PeriodoMatriculaId = o.PeriodoMatriculaId,
            CursoId = o.CursoId,
            DocenteId = o.DocenteId,
            Aula = o.Aula,
            Dia = o.Dia,
            HoraInicio = o.HoraInicio,
            HoraFin = o.HoraFin,
            CupoMaximo = o.CupoMaximo
        };
        await CargarListas(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OfertaFormViewModel vm)
    {
        if (id != vm.Id) return NotFound();

        await ValidarReglas(vm);
        if (!ModelState.IsValid)
        {
            await CargarListas(vm);
            return View(vm);
        }

        var o = await _db.OfertasCurso.FindAsync(id);
        if (o == null) return NotFound();

        o.PeriodoMatriculaId = vm.PeriodoMatriculaId!.Value;
        o.CursoId = vm.CursoId!.Value;
        o.DocenteId = vm.DocenteId!.Value;
        o.Aula = vm.Aula.Trim();
        o.Dia = vm.Dia;
        o.HoraInicio = vm.HoraInicio;
        o.HoraFin = vm.HoraFin;
        o.CupoMaximo = vm.CupoMaximo;
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Oferta actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActiva(int id)
    {
        var o = await _db.OfertasCurso.FindAsync(id);
        if (o == null) return NotFound();

        if (o.Activa && await _db.Matriculas.AnyAsync(m => m.OfertaCursoId == id))
        {
            TempData["Error"] = "No se puede desactivar: hay estudiantes matriculados en esta oferta.";
            return RedirectToAction(nameof(Index));
        }

        o.Activa = !o.Activa;
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = o.Activa ? "Oferta activada." : "Oferta desactivada.";
        return RedirectToAction(nameof(Index));
    }
}