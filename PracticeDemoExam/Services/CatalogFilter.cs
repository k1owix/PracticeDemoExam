using ChudoObuv.Models;

namespace ChudoObuv.Services;

public static class CatalogFilter
{
    public static List<Product> Apply(IEnumerable<Product> products, int? categoryId, string search, SortMode sortMode)
    {
        string text = search.Trim();
        IEnumerable<Product> result = products;
        if (categoryId is not null)
        {
            result = result.Where(p => p.CategoryId == categoryId);
        }
        if (text.Length > 0)
        {
            result = result.Where(p => p.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)
                || p.Description.Contains(text, StringComparison.CurrentCultureIgnoreCase));
        }
        
        result = sortMode switch
        {
            SortMode.PriceAscending => result.OrderBy(p => p.FinalPrice),
            SortMode.PriceDescending => result.OrderByDescending(p => p.FinalPrice),
            _ => result
        };
        return result.ToList();
    }
}
