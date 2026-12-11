using Domain;

namespace DataAccess.Repository;

public interface IRepository<T>
    where T : IBaseEntity
{
    Guid Add(T entity);

    T? Find(Guid id);

    T? Find(Predicate<T> match);

    IEnumerable<T> All();

    IEnumerable<T> FindAll(Predicate<T> match);

    T? Update(T updatedEntity);

    bool Delete(Guid id);

    int DeleteAll(Predicate<T> match);

    void SaveChanges();
}
