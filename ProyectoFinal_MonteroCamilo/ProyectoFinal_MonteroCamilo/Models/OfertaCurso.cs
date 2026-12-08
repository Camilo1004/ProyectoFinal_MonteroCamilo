using System.ComponentModel.DataAnnotations;
namespace ProyectoFinal_MonteroCamilo.Models;

public class OfertaCurso
{
    public int Id { get; set; }

    public int CursoId { get; set; }
    public Curso? Curso { get; set; }

    public int PeriodoMatriculaId { get; set; }
    public PeriodoMatricula? PeriodoMatricula { get; set; }

    public int DocenteId { get; set; }
    public Docente? Docente { get; set; }

    [Required, StringLength(30)] public string Aula { get; set; } = "";
    public DiaSemana Dia { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public int CupoMaximo { get; set; }
    public bool Activa { get; set; } = true;

    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
}