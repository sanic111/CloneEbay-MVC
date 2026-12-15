using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Category (Member 2).</summary>
public sealed class CategoryDAO : BaseDAO<Category>
{
    private static readonly Lazy<CategoryDAO> _instance = new(() => new CategoryDAO());

    private CategoryDAO() { }

    public static CategoryDAO Instance => _instance.Value;

    /// <summary>All categories with the number of visible products (one query).</summary>
    public List<CategoryItem> GetAllWithCount()
    {
        using var db = NewContext();
        return db.Categories.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryItem
            {
                Id = c.Id,
                Name = c.Name ?? "",
                ProductCount = c.Products.Count(p => p.IsActive)
            })
            .ToList();
    }
}
