using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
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
        var rows = db.Categories.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                c.Id,
                c.Name,
                ProductCount = c.Products.Count(p => p.IsActive),
                Image = c.Products.Where(p => p.IsActive).OrderByDescending(p => p.Id).Select(p => p.Images).FirstOrDefault()
            })
            .ToList();

        return rows.Select(r => new CategoryItem
        {
            Id = r.Id,
            Name = r.Name ?? "",
            ProductCount = r.ProductCount,
            ImageUrl = ImageHelper.First(r.Image)
        }).ToList();
    }
}
