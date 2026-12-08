using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace ProyectoFinal_MonteroCamilo.ViewComponents;

public class PaginadorViewModel
{
    public int Pagina { get; set; }
    public int TotalPaginas { get; set; }
    public Func<int, string> Url { get; set; } = _ => "#";
}

public class PaginadorViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(int pagina, int totalPaginas)
    {
        var request = HttpContext.Request;
        var parametros = request.Query
            .Where(q => q.Key != "pagina")
            .ToDictionary(q => q.Key, q => (string?)q.Value.ToString());

        string Url(int p)
        {
            var d = new Dictionary<string, string?>(parametros) { ["pagina"] = p.ToString() };
            return QueryHelpers.AddQueryString(request.Path.ToString(), d);
        }

        return View(new PaginadorViewModel { Pagina = pagina, TotalPaginas = totalPaginas, Url = Url });
    }
}