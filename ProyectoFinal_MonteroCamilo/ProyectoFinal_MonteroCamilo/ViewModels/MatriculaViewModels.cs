using ProyectoFinal_MonteroCamilo.Models;

namespace ProyectoFinal_MonteroCamilo.ViewModels;

public class OfertaItemViewModel
{
    public int OfertaId { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int Creditos { get; set; }
    public string Docente { get; set; } = "";
    public string Horario { get; set; } = "";
    public string Aula { get; set; } = "";
    public int Cuatrimestre { get; set; }
    public int CupoMaximo { get; set; }
    public int Matriculados { get; set; }
    public bool Matriculado { get; set; }
    public int Cupos => CupoMaximo - Matriculados;
}

public class MatriculaIndexViewModel
{
    public PeriodoMatricula? Periodo { get; set; }
    public bool MatriculaAbierta { get; set; }
    public List<OfertaItemViewModel> Ofertas { get; set; } = new();
    public List<int> Cuatrimestres { get; set; } = new();
    public string? Q { get; set; }
    public int? Cuatrimestre { get; set; }
    public int CreditosMatriculados { get; set; }
    public int MaxCreditos { get; set; }
    public int? Creditos { get; set; }
    public List<int> OpcionesCreditos { get; set; } = new();
}

public class OfertaDetalleViewModel
{
    public OfertaCurso Oferta { get; set; } = null!;
    public int Cuatrimestre { get; set; }
    public int Matriculados { get; set; }
    public bool Matriculado { get; set; }
    public bool MatriculaAbierta { get; set; }
    public int Cupos => Oferta.CupoMaximo - Matriculados;
}

public class MisCursosViewModel
{
    public PeriodoMatricula? Periodo { get; set; }
    public bool RetiroAbierto { get; set; }
    public List<Matricula> Matriculas { get; set; } = new();
    public int TotalCreditos { get; set; }
    public int MaxCreditos { get; set; } = 18;
}