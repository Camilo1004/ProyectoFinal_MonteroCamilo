using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MonteroCamilo.Data;
using ProyectoFinal_MonteroCamilo.Models;
using ProyectoFinal_MonteroCamilo.ViewModels;

namespace ProyectoFinal_MonteroCamilo.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class ReportesController : Controller
{
    private readonly ApplicationDbContext _db;
    public ReportesController(ApplicationDbContext db) => _db = db;

    private async Task<ReporteViewModel> Armar(int? periodoId, int? carreraId)
    {
        var vm = new ReporteViewModel
        {
            PeriodoId = periodoId,
            CarreraId = carreraId,
            Periodos = await _db.Periodos.OrderByDescending(p => p.InicioMatricula)
                .Select(p => new SelectListItem(p.Nombre, p.Id.ToString())).ToListAsync(),
            Carreras = await _db.Carreras.OrderBy(c => c.Nombre)
                .Select(c => new SelectListItem(c.Codigo + " - " + c.Nombre, c.Id.ToString())).ToListAsync()
        };
        if (!periodoId.HasValue) return vm;

        var periodo = await _db.Periodos.FindAsync(periodoId.Value);
        if (periodo == null) return vm;
        vm.PeriodoNombre = periodo.Nombre;

        if (carreraId.HasValue)
        {
            var carrera = await _db.Carreras.FindAsync(carreraId.Value);
            if (carrera != null) vm.CarreraNombre = carrera.Codigo + " - " + carrera.Nombre;
        }

        var matriculas = _db.Matriculas
            .Where(m => m.OfertaCurso!.PeriodoMatriculaId == periodoId);
        if (carreraId.HasValue)
            matriculas = matriculas.Where(m => m.Estudiante!.CarreraId == carreraId);

        vm.TotalMatriculas = await matriculas.CountAsync();
        vm.TotalEstudiantes = await matriculas.Select(m => m.EstudianteId).Distinct().CountAsync();

        vm.MasSolicitados = await matriculas
            .GroupBy(m => new
            {
                m.OfertaCurso!.Curso!.Codigo,
                m.OfertaCurso.Curso.Nombre,
                m.OfertaCurso.CupoMaximo
            })
            .Select(g => new FilaCursoReporte
            {
                Codigo = g.Key.Codigo,
                Nombre = g.Key.Nombre,
                Cupo = g.Key.CupoMaximo,
                Matriculados = g.Count()
            })
            .OrderByDescending(f => f.Matriculados)
            .Take(5)
            .ToListAsync();

        // Cursos sin cupo: es una condición de la oferta, no depende de la carrera
        vm.SinCupo = await _db.OfertasCurso
            .Where(o => o.PeriodoMatriculaId == periodoId && o.Activa && o.Matriculas.Count >= o.CupoMaximo)
            .OrderBy(o => o.Curso!.Codigo)
            .Select(o => new FilaCursoReporte
            {
                Codigo = o.Curso!.Codigo,
                Nombre = o.Curso.Nombre,
                Cupo = o.CupoMaximo,
                Matriculados = o.Matriculas.Count
            })
            .ToListAsync();

        return vm;
    }

    public async Task<IActionResult> Index(int? periodoId, int? carreraId)
        => View(await Armar(periodoId, carreraId));

    public async Task<IActionResult> Excel(int? periodoId, int? carreraId)
    {
        if (!periodoId.HasValue) return RedirectToAction(nameof(Index));
        var r = await Armar(periodoId, carreraId);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Reporte de matrícula");

        ws.Cell(1, 1).Value = "Reporte de matrícula";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Cell(2, 1).Value = "Periodo"; ws.Cell(2, 2).Value = r.PeriodoNombre;
        ws.Cell(3, 1).Value = "Carrera"; ws.Cell(3, 2).Value = r.CarreraNombre;
        ws.Cell(4, 1).Value = "Total de estudiantes"; ws.Cell(4, 2).Value = r.TotalEstudiantes;
        ws.Cell(5, 1).Value = "Total de matrículas"; ws.Cell(5, 2).Value = r.TotalMatriculas;

        var fila = 7;
        ws.Cell(fila, 1).Value = "Cursos más solicitados";
        ws.Cell(fila, 1).Style.Font.Bold = true;
        fila++;
        foreach (var (texto, col) in new[] { ("Código", 1), ("Curso", 2), ("Matriculados", 3), ("Cupo", 4) })
        {
            ws.Cell(fila, col).Value = texto;
            ws.Cell(fila, col).Style.Font.Bold = true;
        }
        fila++;
        foreach (var f in r.MasSolicitados)
        {
            ws.Cell(fila, 1).Value = f.Codigo;
            ws.Cell(fila, 2).Value = f.Nombre;
            ws.Cell(fila, 3).Value = f.Matriculados;
            ws.Cell(fila, 4).Value = f.Cupo;
            fila++;
        }

        fila += 1;
        ws.Cell(fila, 1).Value = "Cursos sin cupo";
        ws.Cell(fila, 1).Style.Font.Bold = true;
        fila++;
        foreach (var (texto, col) in new[] { ("Código", 1), ("Curso", 2), ("Matriculados", 3), ("Cupo", 4) })
        {
            ws.Cell(fila, col).Value = texto;
            ws.Cell(fila, col).Style.Font.Bold = true;
        }
        fila++;
        foreach (var f in r.SinCupo)
        {
            ws.Cell(fila, 1).Value = f.Codigo;
            ws.Cell(fila, 2).Value = f.Nombre;
            ws.Cell(fila, 3).Value = f.Matriculados;
            ws.Cell(fila, 4).Value = f.Cupo;
            fila++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Reporte_{r.PeriodoNombre}.xlsx");
    }
}