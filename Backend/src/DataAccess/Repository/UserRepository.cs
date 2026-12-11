using Domain;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repository;

public class UserRepository(DbContext context)
    : RemoteRepository<User>(context), IUserRepository
{
    private readonly SqlContext _context = (SqlContext)context;

    public override User? Find(Guid id)
    {
        var user = _context.Users
            .FirstOrDefault(u => u.Id == id);

        if(user is not null && user.IsVisitor)
        {
            _context.Entry(user)
                .Reference(u => u.VisitorProfile)
                .Load();
        }

        return user;
    }

    public override User? Find(Predicate<User> match)
    {
        var user = _context.Users
            .FirstOrDefault(new Func<User, bool>(match));

        if(user is not null && user.IsVisitor)
        {
            _context.Entry(user)
                .Reference(u => u.VisitorProfile)
                .Load();
        }

        return user;
    }

    public override IEnumerable<User> FindAll(Predicate<User> match)
    {
        var set = _context.Users
            .Include(u => u.VisitorProfile);
        return set.AsEnumerable().Where(new Func<User, bool>(match));
    }

    public IEnumerable<User> FindAllVisitors(Predicate<User> match)
    {
        var visitors = _context.Users
            .Include(u => u.VisitorProfile)
            .ToList()
            .Where(u => u.IsVisitor);

        foreach(var visitor in visitors)
        {
            _context.Entry(visitor.VisitorProfile!)
                .Reference(v => v.CurrentAttraction)
                .Load();

            _context.Entry(visitor.VisitorProfile!)
                .Collection(v => v.Tickets)
                .Load();

            foreach(var ticket in visitor.VisitorProfile!.Tickets)
            {
                if(ticket.SpecialEvent is not null)
                {
                    _context.Entry(ticket.SpecialEvent)
                        .Collection(s => s.Attractions)
                        .Load();
                }
            }
        }

        return visitors.Where(new Func<User, bool>(match));
    }

    public void LoadVisitorTickets(User user)
    {
        _context.Entry(user.VisitorProfile!)
            .Collection(v => v.Tickets)
            .Load();
    }

    public void LoadVisitorCurrentAttraction(User user)
    {
        _context.Entry(user.VisitorProfile!)
            .Reference(v => v.CurrentAttraction)
            .Load();
    }

    public void LoadVisitorPurchaseRecords(User user)
    {
        _context.Entry(user.VisitorProfile!)
            .Collection(v => v.PurchaseRecords)
            .Load();

        foreach(var record in user.VisitorProfile!.PurchaseRecords)
        {
            _context.Entry(record)
                .Reference(r => r.PurchasedReward)
                .Load();
        }
    }
}
