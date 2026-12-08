using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MonteroCamilo.Data;
using ProyectoFinal_MonteroCamilo.Models;
using ProyectoFinal_MonteroCamilo.ViewModels;

namespace ProyectoFinal_MonteroCamilo.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class OcupacionController : Controller
{
    private readonly ApplicationDbContext _db;
    public OcupacionController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? periodoId, int? cursoId, int? docenteId)
    {
        var query = _db.OfertasCurso
            .Include(o => o.Curso).Include(o => o.Docente)
            .Include(o => o.PeriodoMatricula).Include(o => o.Matriculas)
            .AsQueryable();

        if (periodoId.HasValue) query = query.Where(o => o.PeriodoMatriculaId == periodoId);
        if (cursoId.HasValue) query = query.Where(o => o.CursoId == cursoId);
        if (docenteId.HasValue) query = query.Where(o => o.DocenteId == docenteId);

        var ofertas = await query.OrderBy(o => o.Curso!.Codigo).ToListAsync();

        var vm = new OcupacionIndexViewModel
        {
            PeriodoId = periodoId,
            CursoId = cursoId,
            DocenteId = docenteId,
            Items = ofertas.Select(o => new OcupacionItemViewModel
            {
                OfertaId = o.Id,
                Periodo = o.PeriodoMatricula!.Nombre,
                Curso = o.Curso!.Codigo + " - " + o.Curso.Nombre,
                Docente = o.Docente!.Nombre,
                Horario = $"{o.Dia.Nombre()} {o.HoraInicio.ToString("HH:mm")} - {o.HoraFin.ToString("HH:mm")}",
                Matriculados = o.Matriculas.Count,
                Cupo = o.CupoMaximo
            }).ToList(),
            Periodos = await _db.Periodos.OrderByDescending(p => p.InicioMatricula)
                .Select(p => new SelectListItem(p.Nombre, p.Id.ToString())).ToListAsync(),
            Cursos = await _db.Cursos.OrderBy(c => c.Codigo)
                .Select(c => new SelectListItem(c.Codigo + " - " + c.Nombre, c.Id.ToString())).ToListAsync(),
            Docentes = await _db.Docentes.OrderBy(d => d.Nombre)
                .Select(d => new SelectListItem(d.Nombre, d.Id.ToString())).ToListAsync()
        };
        return View(vm);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var oferta = await _db.OfertasCurso
            .Include(o => o.Curso).Include(o => o.Docente).Include(o => o.PeriodoMatricula)
            .Include(o => o.Matriculas).ThenInclude(m => m.Estudiante).ThenInclude(e => e!.Carrera)
            .FirstOrDefaultAsync(o => o.Id == id);
        return oferta == null ? NotFound() : View(oferta);
    }
}