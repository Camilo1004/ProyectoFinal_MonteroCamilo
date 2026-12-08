using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoFinal_MonteroCamilo.ViewModels;

public class OcupacionItemViewModel
{
    public int OfertaId { get; set; }
    public string Periodo { get; set; } = "";
    public string Curso { get; set; } = "";
    public string Docente { get; set; } = "";
    public string Horario { get; set; } = "";
    public int Matriculados { get; set; }
    public int Cupo { get; set; }
    public int Porcentaje => Cupo <= 0 ? 0 : Matriculados * 100 / Cupo;
}

public class OcupacionIndexViewModel
{
    public List<OcupacionItemViewModel> Items { get; set; } = new();
    public List<SelectListItem> Periodos { get; set; } = new();
    public List<SelectListItem> Cursos { get; set; } = new();
    public List<SelectListItem> Docentes { get; set; } = new();
    public int? PeriodoId { get; set; }
    public int? CursoId { get; set; }
    public int? DocenteId { get; set; }
}

public class FilaCursoReporte
{
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int Matriculados { get; set; }
    public int Cupo { get; set; }
}

public class ReporteViewModel
{
    public List<SelectListItem> Periodos { get; set; } = new();
    public List<SelectListItem> Carreras { get; set; } = new();
    public int? PeriodoId { get; set; }
    public int? CarreraId { get; set; }
    public string PeriodoNombre { get; set; } = "";
    public string CarreraNombre { get; set; } = "Todas las carreras";
    public int TotalEstudiantes { get; set; }
    public int TotalMatriculas { get; set; }
    public List<FilaCursoReporte> MasSolicitados { get; set; } = new();
    public List<FilaCursoReporte> SinCupo { get; set; } = new();
}