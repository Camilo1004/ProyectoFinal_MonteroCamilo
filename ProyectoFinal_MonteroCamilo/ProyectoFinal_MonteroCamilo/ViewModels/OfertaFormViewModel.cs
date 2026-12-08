using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoFinal_MonteroCamilo.Models;

namespace ProyectoFinal_MonteroCamilo.ViewModels;

public class OfertaFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Seleccione un periodo.")]
    [Display(Name = "Periodo")]
    public int? PeriodoMatriculaId { get; set; }

    [Required(ErrorMessage = "Seleccione un curso.")]
    [Display(Name = "Curso")]
    public int? CursoId { get; set; }

    [Required(ErrorMessage = "Seleccione un docente.")]
    [Display(Name = "Docente")]
    public int? DocenteId { get; set; }

    [Required(ErrorMessage = "El aula es obligatoria."), StringLength(30)]
    public string Aula { get; set; } = "";

    [Display(Name = "Día")]
    public DiaSemana Dia { get; set; } = DiaSemana.Lunes;

    [DataType(DataType.Time), Display(Name = "Hora de inicio")]
    public TimeOnly HoraInicio { get; set; } = new TimeOnly(8, 0);

    [DataType(DataType.Time), Display(Name = "Hora de fin")]
    public TimeOnly HoraFin { get; set; } = new TimeOnly(10, 0);

    [Range(1, 500, ErrorMessage = "El cupo máximo debe ser un número entero mayor que cero.")]
    [Display(Name = "Cupo máximo")]
    public int CupoMaximo { get; set; } = 30;

    [ValidateNever] public List<SelectListItem> Periodos { get; set; } = new();
    [ValidateNever] public List<SelectListItem> Cursos { get; set; } = new();
    [ValidateNever] public List<SelectListItem> Docentes { get; set; } = new();
    [ValidateNever] public List<SelectListItem> Dias { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (HoraFin <= HoraInicio)
            yield return new ValidationResult(
                "La hora de fin debe ser posterior a la hora de inicio.",
                new[] { nameof(HoraFin) });
    }
}