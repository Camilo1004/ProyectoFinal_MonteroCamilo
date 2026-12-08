using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MonteroCamilo.Data;
using ProyectoFinal_MonteroCamilo.Models;
using ProyectoFinal_MonteroCamilo.ViewModels;
using ProyectoFinal_MonteroCamilo.Services;

namespace ProyectoFinal_MonteroCamilo.Controllers;

[Authorize(Roles = Roles.Estudiante)]
public class MatriculaController : Controller
{
    private const int MaxCreditos = 18;
    private readonly ApplicationDbContext _db;
    public MatriculaController(ApplicationDbContext db) => _db = db;

    private static DateOnly Hoy => DateOnly.FromDateTime(DateTime.Today);

    private async Task<Estudiante?> EstudianteActual()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return await _db.Estudiantes.FirstOrDefaultAsync(e => e.UserId == userId && e.Activo);
    }

    // Periodo vigente: desde que abre la matrícula hasta que cierra el retiro
    private async Task<PeriodoMatricula?> PeriodoVigente()
    {
        var hoy = Hoy;
        return await _db.Periodos
            .Where(p => p.InicioMatricula <= hoy && p.CierreRetiro >= hoy)
            .OrderByDescending(p => p.InicioMatricula)
            .FirstOrDefaultAsync();
    }

    // ---------- HU-09: cursos disponibles ----------

    public async Task<IActionResult> Index(string? q, int? cuatrimestre, int? creditos)
    {
        var est = await EstudianteActual();
        if (est == null) return Forbid();

        var periodo = await PeriodoVigente();
        var vm = new MatriculaIndexViewModel
        {
            Periodo = periodo,
            Q = q,
            Cuatrimestre = cuatrimestre,
            Creditos = creditos,
            MaxCreditos = MaxCreditos
        };
        if (periodo == null) return View(vm);

        vm.MatriculaAbierta = periodo.MatriculaAbierta(Hoy);

        var plan = await _db.CarreraCursos
            .Where(x => x.CarreraId == est.CarreraId)
            .ToDictionaryAsync(x => x.CursoId, x => x.Cuatrimestre);

        var misOfertasIds = await _db.Matriculas
            .Where(m => m.EstudianteId == est.Id && m.OfertaCurso!.PeriodoMatriculaId == periodo.Id)
            .Select(m => m.OfertaCursoId).ToListAsync();

        var ocupados = await _db.Matriculas
            .Where(m => m.OfertaCurso!.PeriodoMatriculaId == periodo.Id)
            .GroupBy(m => m.OfertaCursoId)
            .Select(g => new { Id = g.Key, N = g.Count() })
            .ToDictionaryAsync(x => x.Id, x => x.N);

        var ofertas = await _db.OfertasCurso
            .Include(o => o.Curso).Include(o => o.Docente)
            .Where(o => o.PeriodoMatriculaId == periodo.Id && o.Activa && o.Curso!.Activo)
            .ToListAsync();

        vm.OpcionesCreditos = ofertas.Where(o => plan.ContainsKey(o.CursoId))
    .Select(o => o.Curso!.Creditos).Distinct().OrderBy(c => c).ToList();

        vm.Cuatrimestres = plan.Values.Distinct().OrderBy(c => c).ToList();
        vm.Ofertas = ofertas
            .Where(o => plan.ContainsKey(o.CursoId))
            .Select(o => new OfertaItemViewModel
            {
                OfertaId = o.Id,
                Codigo = o.Curso!.Codigo,
                Nombre = o.Curso.Nombre,
                Creditos = o.Curso.Creditos,
                Docente = o.Docente?.Nombre ?? "-",
                Horario = $"{o.Dia.Nombre()} {o.HoraInicio.ToString("HH:mm")} - {o.HoraFin.ToString("HH:mm")}",
                Aula = o.Aula,
                Cuatrimestre = plan[o.CursoId],
                CupoMaximo = o.CupoMaximo,
                Matriculados = ocupados.GetValueOrDefault(o.Id),
                Matriculado = misOfertasIds.Contains(o.Id)
            })
            .Where(i => string.IsNullOrWhiteSpace(q)
                || i.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase)
                || i.Codigo.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Where(i => !cuatrimestre.HasValue || i.Cuatrimestre == cuatrimestre)
            .Where(i => !creditos.HasValue || i.Creditos == creditos)
            .OrderBy(i => i.Cuatrimestre).ThenBy(i => i.Codigo)
            .ToList();

        vm.CreditosMatriculados = await _db.Matriculas
            .Where(m => m.EstudianteId == est.Id && m.OfertaCurso!.PeriodoMatriculaId == periodo.Id)
            .SumAsync(m => m.OfertaCurso!.Curso!.Creditos);

        return View(vm);
    }

    // ---------- HU-10: detalle ----------

    public async Task<IActionResult> Detalle(int id)
    {
        var est = await EstudianteActual();
        if (est == null) return Forbid();

        var oferta = await _db.OfertasCurso
            .Include(o => o.Curso).ThenInclude(c => c!.Prerrequisitos)
            .Include(o => o.Docente).Include(o => o.PeriodoMatricula)
            .FirstOrDefaultAsync(o => o.Id == id && o.Activa);
        if (oferta == null) return NotFound();

        var plan = await _db.CarreraCursos
            .FirstOrDefaultAsync(x => x.CarreraId == est.CarreraId && x.CursoId == oferta.CursoId);
        if (plan == null) return NotFound();

        return View(new OfertaDetalleViewModel
        {
            Oferta = oferta,
            Cuatrimestre = plan.Cuatrimestre,
            Matriculados = await _db.Matriculas.CountAsync(m => m.OfertaCursoId == id),
            Matriculado = await _db.Matriculas.AnyAsync(m => m.EstudianteId == est.Id && m.OfertaCursoId == id),
            MatriculaAbierta = oferta.PeriodoMatricula!.MatriculaAbierta(Hoy)
        });
    }

    // ---------- HU-11 y HU-12: matricular (AJAX) ----------

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Matricular(int ofertaId)
    {
        var est = await EstudianteActual();
        if (est == null)
            return Json(new { ok = false, mensaje = "No se encontró su perfil de estudiante activo." });

        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var oferta = await _db.OfertasCurso
            .Include(o => o.Curso).ThenInclude(c => c!.Prerrequisitos)
            .Include(o => o.PeriodoMatricula)
            .FirstOrDefaultAsync(o => o.Id == ofertaId);

        if (oferta == null || !oferta.Activa || !oferta.Curso!.Activo)
            return Json(new { ok = false, mensaje = "El curso no está disponible." });

        if (!await _db.CarreraCursos.AnyAsync(x => x.CarreraId == est.CarreraId && x.CursoId == oferta.CursoId))
            return Json(new { ok = false, mensaje = "El curso no pertenece al plan de estudios de su carrera." });

        if (!oferta.PeriodoMatricula!.MatriculaAbierta(Hoy))
            return Json(new { ok = false, mensaje = "El periodo de matrícula no está abierto." });

        if (await _db.Matriculas.AnyAsync(m => m.EstudianteId == est.Id && m.OfertaCursoId == ofertaId))
            return Json(new { ok = false, mensaje = "Ya está matriculado en este curso." });

        var ocupados = await _db.Matriculas.CountAsync(m => m.OfertaCursoId == ofertaId);
        if (ocupados >= oferta.CupoMaximo)
            return Json(new { ok = false, mensaje = "No hay cupos disponibles en este curso." });

        // Prerrequisitos aprobados
        var prereqIds = oferta.Curso.Prerrequisitos.Select(p => p.Id).ToList();
        if (prereqIds.Count > 0)
        {
            var aprobados = await _db.Matriculas
                .Where(m => m.EstudianteId == est.Id && m.Aprobada && prereqIds.Contains(m.OfertaCurso!.CursoId))
                .Select(m => m.OfertaCurso!.CursoId).Distinct().ToListAsync();
            var faltan = oferta.Curso.Prerrequisitos
                .Where(p => !aprobados.Contains(p.Id)).Select(p => p.Codigo).ToList();
            if (faltan.Count > 0)
                return Json(new { ok = false, mensaje = "Debe aprobar primero: " + string.Join(", ", faltan) + "." });
        }

        // Choque de horario y límite de créditos
        var actuales = await _db.Matriculas
            .Include(m => m.OfertaCurso).ThenInclude(o => o!.Curso)
            .Where(m => m.EstudianteId == est.Id && m.OfertaCurso!.PeriodoMatriculaId == oferta.PeriodoMatriculaId)
            .ToListAsync();

        var choque = actuales.FirstOrDefault(m =>
            m.OfertaCurso!.Dia == oferta.Dia
            && m.OfertaCurso.HoraInicio < oferta.HoraFin
            && oferta.HoraInicio < m.OfertaCurso.HoraFin);
        if (choque != null)
            return Json(new { ok = false, mensaje = $"Choca de horario con {choque.OfertaCurso!.Curso!.Codigo} - {choque.OfertaCurso.Curso.Nombre}." });

        var creditos = actuales.Sum(m => m.OfertaCurso!.Curso!.Creditos);
        if (creditos + oferta.Curso.Creditos > MaxCreditos)
            return Json(new { ok = false, mensaje = $"Superaría el máximo de {MaxCreditos} créditos por periodo (lleva {creditos})." });

        _db.Matriculas.Add(new Matricula { EstudianteId = est.Id, OfertaCursoId = ofertaId });
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return Json(new
        {
            ok = true,
            mensaje = $"Se matriculó en {oferta.Curso.Codigo} - {oferta.Curso.Nombre}.",
            cupos = oferta.CupoMaximo - ocupados - 1,
            creditos = creditos + oferta.Curso.Creditos
        });
    }

    // ---------- HU-14: mis cursos ----------

    public async Task<IActionResult> MisCursos()
    {
        var est = await EstudianteActual();
        if (est == null) return Forbid();

        var periodo = await PeriodoVigente();
        var vm = new MisCursosViewModel { Periodo = periodo };
        if (periodo == null) return View(vm);

        vm.RetiroAbierto = periodo.RetiroAbierto(Hoy);
        vm.Matriculas = await _db.Matriculas
            .Include(m => m.OfertaCurso).ThenInclude(o => o!.Curso)
            .Include(m => m.OfertaCurso).ThenInclude(o => o!.Docente)
            .Where(m => m.EstudianteId == est.Id && m.OfertaCurso!.PeriodoMatriculaId == periodo.Id)
            .OrderBy(m => m.OfertaCurso!.Curso!.Codigo)
            .ToListAsync();
        vm.TotalCreditos = vm.Matriculas.Sum(m => m.OfertaCurso!.Curso!.Creditos);
        return View(vm);
    }

    // ---------- HU-13: retirar (AJAX) ----------

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Retirar(int matriculaId)
    {
        var est = await EstudianteActual();
        if (est == null)
            return Json(new { ok = false, mensaje = "No se encontró su perfil de estudiante activo." });

        var m = await _db.Matriculas
            .Include(x => x.OfertaCurso).ThenInclude(o => o!.PeriodoMatricula)
            .Include(x => x.OfertaCurso).ThenInclude(o => o!.Curso)
            .FirstOrDefaultAsync(x => x.Id == matriculaId && x.EstudianteId == est.Id);

        if (m == null)
            return Json(new { ok = false, mensaje = "No se encontró la matrícula." });
        if (m.Aprobada)
            return Json(new { ok = false, mensaje = "No puede retirar un curso ya aprobado." });
        if (!m.OfertaCurso!.PeriodoMatricula!.RetiroAbierto(Hoy))
            return Json(new { ok = false, mensaje = "El periodo de retiro no está abierto." });

        var periodoId = m.OfertaCurso.PeriodoMatriculaId;
        var nombre = m.OfertaCurso.Curso!.Codigo + " - " + m.OfertaCurso.Curso.Nombre;

        _db.Matriculas.Remove(m);
        await _db.SaveChangesAsync();

        var creditos = await _db.Matriculas
            .Where(x => x.EstudianteId == est.Id && x.OfertaCurso!.PeriodoMatriculaId == periodoId)
            .SumAsync(x => x.OfertaCurso!.Curso!.Creditos);

        return Json(new { ok = true, mensaje = $"Se retiró {nombre}. El cupo fue liberado.", creditos });
    }

    public async Task<IActionResult> Comprobante()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var est = await _db.Estudiantes.Include(e => e.Carrera)
            .FirstOrDefaultAsync(e => e.UserId == userId && e.Activo);
        if (est == null) return Forbid();

        var periodo = await PeriodoVigente();
        if (periodo == null) return NotFound();

        var matriculas = await _db.Matriculas
            .Include(m => m.OfertaCurso).ThenInclude(o => o!.Curso)
            .Where(m => m.EstudianteId == est.Id && m.OfertaCurso!.PeriodoMatriculaId == periodo.Id)
            .OrderBy(m => m.OfertaCurso!.Curso!.Codigo)
            .ToListAsync();

        if (matriculas.Count == 0)
        {
            TempData["Error"] = "Aún no tiene cursos matriculados para generar el comprobante.";
            return RedirectToAction(nameof(MisCursos));
        }

        var pdf = ComprobantePdf.Generar(est, periodo, matriculas);
        return File(pdf, "application/pdf", $"Comprobante_{periodo.Nombre}.pdf");
    }
}