using Microsoft.AspNetCore.Mvc;

namespace ProyectoFinal_MonteroCamilo.ViewComponents;

public class MensajesViewModel
{
    public string? Ok { get; set; }
    public string? Error { get; set; }
}

public class MensajesViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var temp = ViewContext.TempData;
        return View(new MensajesViewModel
        {
            Ok = temp["Mensaje"] as string,
            Error = temp["Error"] as string
        });
    }
}