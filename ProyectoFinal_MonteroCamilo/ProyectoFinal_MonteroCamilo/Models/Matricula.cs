namespace ProyectoFinal_MonteroCamilo.Models;

public class Matricula
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }
    public int OfertaCursoId { get; set; }
    public OfertaCurso? OfertaCurso { get; set; }
    public DateTime FechaMatricula { get; set; } = DateTime.Now;
    public bool Aprobada { get; set; }
}