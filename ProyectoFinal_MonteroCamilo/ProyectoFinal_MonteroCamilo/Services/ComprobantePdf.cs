using ProyectoFinal_MonteroCamilo.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProyectoFinal_MonteroCamilo.Services;

public static class ComprobantePdf
{
    public static byte[] Generar(Estudiante est, PeriodoMatricula periodo, List<Matricula> matriculas)
    {
        var total = matriculas.Sum(m => m.OfertaCurso!.Curso!.Creditos);

        return Document.Create(doc =>
        {
            doc.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(t => t.FontSize(11));

                page.Header().Column(col =>
                {
                    col.Item().Text("Universidad Fidélitas").FontSize(18).Bold();
                    col.Item().Text("Comprobante de matrícula").FontSize(14);
                });

                page.Content().PaddingVertical(15).Column(col =>
                {
                    col.Spacing(5);
                    col.Item().Text($"Estudiante: {est.NombreCompleto}");
                    col.Item().Text($"Cédula: {est.Cedula}");
                    col.Item().Text($"Carrera: {est.Carrera?.Codigo} - {est.Carrera?.Nombre}");
                    col.Item().Text($"Periodo: {periodo.Nombre}");

                    col.Item().PaddingTop(12).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(65);
                            c.RelativeColumn();
                            c.ConstantColumn(55);
                            c.ConstantColumn(95);
                        });

                        table.Header(h =>
                        {
                            h.Cell().Element(Encabezado).Text("Código");
                            h.Cell().Element(Encabezado).Text("Curso");
                            h.Cell().Element(Encabezado).Text("Créditos");
                            h.Cell().Element(Encabezado).Text("Fecha");
                        });

                        foreach (var m in matriculas)
                        {
                            var curso = m.OfertaCurso!.Curso!;
                            table.Cell().Element(Celda).Text(curso.Codigo);
                            table.Cell().Element(Celda).Text(curso.Nombre);
                            table.Cell().Element(Celda).Text(curso.Creditos.ToString());
                            table.Cell().Element(Celda).Text(m.FechaMatricula.ToString("dd/MM/yyyy"));
                        }
                    });

                    col.Item().PaddingTop(8).AlignRight().Text($"Total de créditos: {total}").Bold();
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm} - Página ");
                    x.CurrentPageNumber();
                });
            });
        }).GeneratePdf();
    }

    private static IContainer Encabezado(IContainer c)
        => c.Background(Colors.Grey.Lighten2).Padding(4).DefaultTextStyle(x => x.SemiBold());

    private static IContainer Celda(IContainer c)
        => c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4);
}