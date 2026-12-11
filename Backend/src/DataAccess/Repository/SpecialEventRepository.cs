using Domain;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repository;

public class SpecialEventRepository(DbContext context)
    : RemoteRepository<SpecialEvent>(context), ISpecialEventRepository
{
    private readonly SqlContext _context = (SqlContext)context;

    public override SpecialEvent? Find(Guid id)
    {
        var @event = _context.SpecialEvents
            .FirstOrDefault(u => u.Id == id);

        if(@event is not null)
        {
            _context.Entry(@event)
                .Collection(u => u.Attractions)
                .Load();
        }

        return @event;
    }
}
