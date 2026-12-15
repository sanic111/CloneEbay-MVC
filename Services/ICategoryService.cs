using BusinessObjects.DTOs;

namespace Services;

public interface ICategoryService
{
    List<CategoryItem> GetAll();
}
