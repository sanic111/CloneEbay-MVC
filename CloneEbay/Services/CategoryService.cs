using BusinessObjects.DTOs;
using Microsoft.Extensions.Caching.Memory;
using Repositories;

namespace Services;

/// <summary>Categories change rarely and are needed on every list page -> cached for a few minutes.</summary>
public class CategoryService : ICategoryService
{
    private const string CacheKey = "categories:all";
    private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(5);

    private readonly ICategoryRepository _categories;
    private readonly IMemoryCache _cache;

    public CategoryService(ICategoryRepository categories, IMemoryCache cache)
    {
        _categories = categories;
        _cache = cache;
    }

    public List<CategoryItem> GetAll()
    {
        return _cache.GetOrCreate(CacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheTime;
            return _categories.GetAllWithCount();
        }) ?? new List<CategoryItem>();
    }
}
