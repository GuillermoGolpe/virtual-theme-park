using Domain;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repository;

public class AttractionRepository(DbContext context)
    : RemoteRepository<Attraction>(context), IAttractionRepository
{
    private readonly SqlContext _context = (SqlContext)context;

    public override Attraction? Find(Guid id)
    {
        var attraction = _context.Attractions
            .FirstOrDefault(a => a.Id == id);

        if(attraction is not null)
        {
            _context.Entry(attraction)
                .Collection(a => a.Incidents)
                .Load();
            _context.Entry(attraction)
                .Collection(a => a.Maintenances)
                .Load();
        }

        return attraction;
    }

    public override IEnumerable<Attraction> All()
    {
        return _context.Attractions
                .Include(a => a.Incidents)
                .Include(a => a.Maintenances)
                .AsEnumerable();
    }
}
