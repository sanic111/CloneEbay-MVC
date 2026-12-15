using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>
/// Generic CRUD for entities whose primary key is an int column named Id.
/// Every DAO is a Singleton (see the Instance property of the concrete classes) and opens a short-lived
/// DbContext per call, so DAOs are stateless and thread-safe.
/// </summary>
public abstract class BaseDAO<T> where T : class
{
    protected static CloneEbayContext NewContext() => new CloneEbayContext();

    public virtual List<T> GetAll()
    {
        using var db = NewContext();
        return db.Set<T>().AsNoTracking().ToList();
    }

    public virtual T? GetById(int id)
    {
        using var db = NewContext();
        return db.Set<T>().AsNoTracking().FirstOrDefault(e => EF.Property<int>(e, "Id") == id);
    }

    public virtual T Add(T entity)
    {
        using var db = NewContext();
        db.Set<T>().Add(entity);
        db.SaveChanges();
        return entity;
    }

    public virtual bool Update(T entity)
    {
        using var db = NewContext();
        db.Set<T>().Update(entity);
        return db.SaveChanges() > 0;
    }

    public virtual bool Delete(int id)
    {
        using var db = NewContext();
        var existing = db.Set<T>().FirstOrDefault(e => EF.Property<int>(e, "Id") == id);
        if (existing == null) return false;
        db.Set<T>().Remove(existing);
        db.SaveChanges();
        return true;
    }
}
