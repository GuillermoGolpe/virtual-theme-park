using Domain;

namespace DataAccess.Repository;

public interface IUserRepository : IRepository<User>
{
    IEnumerable<User> FindAllVisitors(Predicate<User> match);

    void LoadVisitorTickets(User user);

    void LoadVisitorCurrentAttraction(User user);

    void LoadVisitorPurchaseRecords(User user);
}
