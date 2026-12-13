using System.Data;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

public sealed class AddressDAO : BaseDAO<Address>
{
    private static readonly Lazy<AddressDAO> _instance = new(() => new AddressDAO());
    private AddressDAO() { }
    public static AddressDAO Instance => _instance.Value;

    public List<Address> GetByUser(int userId)
    {
        using var db = NewContext();
        return db.Addresses.AsNoTracking().Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault == true).ThenBy(a => a.Id).ToList();
    }

    private static T Write<T>(Func<CloneEbayContext, T> action)
    {
        using var context = NewContext();
        return context.Database.CreateExecutionStrategy().Execute(() =>
        {
            using var db = NewContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
            var result = action(db);
            db.SaveChanges();
            tx.Commit();
            return result;
        });
    }

    private static void ChooseDefault(List<Address> rows, Address chosen)
    {
        foreach (var row in rows) row.IsDefault = ReferenceEquals(row, chosen);
    }

    public string? SaveForUser(int userId, Address input) => Write<string?>(db =>
    {
        var rows = db.Addresses.Where(a => a.UserId == userId).OrderBy(a => a.Id).ToList();
        Address target;
        if (input.Id == 0)
        {
            target = new Address { UserId = userId };
            db.Addresses.Add(target);
            rows.Add(target);
        }
        else
        {
            var existing = rows.FirstOrDefault(a => a.Id == input.Id);
            if (existing == null) return "Address not found.";
            if (db.Orders.Any(o => o.AddressId == existing.Id))
                return "This address is used by an order. Add a new address instead to preserve order history.";
            target = existing;
        }
        target.FullName = input.FullName;
        target.Phone = input.Phone;
        target.Street = input.Street;
        target.Street2 = input.Street2;
        target.PostalCode = input.PostalCode;
        target.City = input.City;
        target.State = input.State;
        target.Country = input.Country;
        var chosen = input.IsDefault == true ? target : rows.FirstOrDefault(a => a.IsDefault == true) ?? rows[0];
        ChooseDefault(rows, chosen);
        return null;
    });

    public string? SetDefaultForUser(int userId, int id) => Write<string?>(db =>
    {
        var rows = db.Addresses.Where(a => a.UserId == userId).OrderBy(a => a.Id).ToList();
        var chosen = rows.FirstOrDefault(a => a.Id == id);
        if (chosen == null) return "Address not found.";
        ChooseDefault(rows, chosen);
        return null;
    });

    public string? DeleteForUser(int userId, int id) => Write<string?>(db =>
    {
        var rows = db.Addresses.Where(a => a.UserId == userId).OrderBy(a => a.Id).ToList();
        var target = rows.FirstOrDefault(a => a.Id == id);
        if (target == null) return "Address not found.";
        if (db.Orders.Any(o => o.AddressId == id)) return "This address is used by an order and cannot be deleted.";
        db.Addresses.Remove(target);
        rows.Remove(target);
        if (rows.Count > 0) ChooseDefault(rows, rows.FirstOrDefault(a => a.IsDefault == true) ?? rows[0]);
        return null;
    });
}
