using Microsoft.AspNetCore.Mvc;

namespace ProyectoFinal_MonteroCamilo.ViewComponents;

public class BarraCreditosViewModel
{
    public int Creditos { get; set; }
    public int Maximo { get; set; }
    public int Porcentaje => Maximo <= 0 ? 0 : Math.Min(100, Creditos * 100 / Maximo);
}

public class BarraCreditosViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(int creditos, int maximo)
        => View(new BarraCreditosViewModel { Creditos = creditos, Maximo = maximo });
}