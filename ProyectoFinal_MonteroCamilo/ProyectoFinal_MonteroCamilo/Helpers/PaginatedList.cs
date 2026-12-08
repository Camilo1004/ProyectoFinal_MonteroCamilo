using Microsoft.EntityFrameworkCore;

namespace ProyectoFinal_MonteroCamilo.Helpers;

public class PaginatedList<T>
{
    public List<T> Items { get; }
    public int PageIndex { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    private PaginatedList(List<T> items, int count, int pageIndex, int totalPages)
    {
        Items = items;
        TotalCount = count;
        PageIndex = pageIndex;
        TotalPages = totalPages;
    }

    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        var count = await source.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        pageIndex = Math.Clamp(pageIndex, 1, totalPages);
        var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PaginatedList<T>(items, count, pageIndex, totalPages);
    }
}