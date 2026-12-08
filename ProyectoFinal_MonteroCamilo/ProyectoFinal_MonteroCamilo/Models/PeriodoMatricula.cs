using System.ComponentModel.DataAnnotations;
namespace ProyectoFinal_MonteroCamilo.Models;

public class PeriodoMatricula : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(30)]
    public string Nombre { get; set; } = "";

    [DataType(DataType.Date), Display(Name = "Apertura de matrícula")]
    public DateOnly InicioMatricula { get; set; }

    [DataType(DataType.Date), Display(Name = "Cierre de matrícula")]
    public DateOnly CierreMatricula { get; set; }

    [DataType(DataType.Date), Display(Name = "Apertura de retiro")]
    public DateOnly InicioRetiro { get; set; }

    [DataType(DataType.Date), Display(Name = "Cierre de retiro")]
    public DateOnly CierreRetiro { get; set; }

    public ICollection<OfertaCurso> Ofertas { get; set; } = new List<OfertaCurso>();

    public bool MatriculaAbierta(DateOnly hoy) => hoy >= InicioMatricula && hoy <= CierreMatricula;
    public bool RetiroAbierto(DateOnly hoy) => hoy >= InicioRetiro && hoy <= CierreRetiro;

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (CierreMatricula <= InicioMatricula)
            yield return new ValidationResult(
                "La fecha de cierre de matrícula debe ser posterior a la de apertura.",
                new[] { nameof(CierreMatricula) });

        if (CierreRetiro <= InicioRetiro)
            yield return new ValidationResult(
                "La fecha de cierre de retiro debe ser posterior a la de apertura.",
                new[] { nameof(CierreRetiro) });
    }
}