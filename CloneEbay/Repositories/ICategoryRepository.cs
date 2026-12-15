using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Repositories;

public interface ICategoryRepository
{
    List<CategoryItem> GetAllWithCount();
    Category? GetById(int id);
}
