using BusinessObjects.DTOs;
using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class CategoryRepository : ICategoryRepository
{
    public List<CategoryItem> GetAllWithCount() => CategoryDAO.Instance.GetAllWithCount();
    public Category? GetById(int id) => CategoryDAO.Instance.GetById(id);
}
