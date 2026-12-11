using Domain;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repository;

public abstract class RemoteRepository<T>(DbContext context) : IRepository<T>
    where T : class, IBaseEntity
{
    private readonly DbContext _context = context;

    // The DbSet name has the convention of being named 'class name' + s
    // For example: Users is 'User' + s, same with Resources, etc.
    private readonly string _dbSetName = typeof(T).Name + "s";

    private DbSet<T>? _set = null;
    private DbSet<T> Set
    {
        get
        {
            if(_set is null)
            {
                var contextType = _context.GetType();
                var dbProperty = contextType.GetProperty(_dbSetName);

                // Get the value of _context.'_dbSetName'
                // For example: _context.Users, etc.
                _set = (DbSet<T>)dbProperty?.GetValue(_context)!;
            }

            return _set;
        }
    }

    public virtual Guid Add(T v)
    {
        var added = Set.Add(v).Entity;
        return added.Id;
    }

    public virtual T? Find(Guid id)
    {
        return Set.FirstOrDefault(e => e.Id == id);
    }

    public virtual T? Find(Predicate<T> match)
    {
        return Set.FirstOrDefault(new Func<T, bool>(match));
    }

    public virtual IEnumerable<T> All()
    {
        return Set.AsEnumerable();
    }

    public virtual IEnumerable<T> FindAll(Predicate<T> match)
    {
        return Set.AsEnumerable().Where(new Func<T, bool>(match));
    }

    public virtual T? Update(T updated)
    {
        if(Set.Find(updated.Id) is null)
        {
            return null;
        }

        Set.Update(updated);
        return updated;
    }

    public virtual bool Delete(Guid id)
    {
        T? toDelete = Set.Find(id);
        if(toDelete is null)
        {
            return false;
        }

        Set.Remove(toDelete);
        return true;
    }

    public virtual int DeleteAll(Predicate<T> match)
    {
        var toDelete = FindAll(match);
        if(!toDelete.Any())
        {
            return 0;
        }

        var amountToDelete = toDelete.Count();
        Set.RemoveRange(toDelete);
        return amountToDelete;
    }

    public virtual void SaveChanges()
    {
        _context.SaveChanges();
    }
}
