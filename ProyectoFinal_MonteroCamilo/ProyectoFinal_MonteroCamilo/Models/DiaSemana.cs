namespace ProyectoFinal_MonteroCamilo.Models;

public enum DiaSemana { Lunes = 1, Martes, Miercoles, Jueves, Viernes, Sabado }

public static class DiaSemanaExtensions
{
    public static string Nombre(this DiaSemana d) => d switch
    {
        DiaSemana.Miercoles => "Miércoles",
        DiaSemana.Sabado => "Sábado",
        _ => d.ToString()
    };
}