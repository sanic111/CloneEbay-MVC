namespace Repositories;

/// <summary>Generic CRUD every repository exposes. Entity specific queries go in the derived interface.</summary>
public interface IBaseRepository<T> where T : class
{
    List<T> GetAll();
    T? GetById(int id);
    T Add(T entity);
    bool Update(T entity);
    bool Delete(int id);
}
