using Microsoft.EntityFrameworkCore;

namespace PharmacyApi.Data.Stores;

public class SqlDataStore<T> : IDataStore<T> where T : class
{
    private readonly PharmacyDbContext _db;

    public SqlDataStore(PharmacyDbContext db)
    {
        _db = db;
    }

    public async Task<List<T>> ReadAllAsync()
    {
        return await _db.Set<T>().AsNoTracking().ToListAsync();
    }

    public async Task WriteAllAsync(List<T> items)
    {
        var dbSet = _db.Set<T>();
        dbSet.RemoveRange(await dbSet.ToListAsync());
        dbSet.AddRange(items);
        await _db.SaveChangesAsync();
    }

    public async Task<TResult> UpdateAsync<TResult>(Func<List<T>, TResult> updateAction)
    {
        var dbSet = _db.Set<T>();
        var items = await dbSet.ToListAsync();

        var originalIds = items.Select(GetId).ToHashSet();

        var result = updateAction(items);

        // Detect new items added by the update action
        foreach (var item in items)
        {
            var id = GetId(item);
            if (!originalIds.Contains(id))
            {
                dbSet.Add(item);
            }
        }

        // Detect removed items
        var currentIds = items.Select(GetId).ToHashSet();
        var tracked = _db.ChangeTracker.Entries<T>()
            .Where(e => e.State != EntityState.Added)
            .ToList();

        foreach (var entry in tracked)
        {
            var id = GetId(entry.Entity);
            if (!currentIds.Contains(id))
            {
                entry.State = EntityState.Deleted;
            }
        }

        await _db.SaveChangesAsync();
        return result;
    }

    private static object GetId(T entity)
    {
        var prop = typeof(T).GetProperty("Id");
        return prop?.GetValue(entity) ?? throw new InvalidOperationException($"Entity {typeof(T).Name} has no Id property.");
    }
}
