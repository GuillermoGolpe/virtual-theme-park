using Domain;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repository;

public class AttractionEntryRecordRepository(DbContext context)
    : RemoteRepository<AttractionEntryRecord>(context),
      IAttractionEntryRecordRepository
{
    private readonly SqlContext _context = (SqlContext)context;

    public override IEnumerable<AttractionEntryRecord> FindAll(
            Predicate<AttractionEntryRecord> match)
    {
        var set = _context.AttractionEntryRecords
            .Include(r => r.Attraction)
            .Include(r => r.User)
            .Include(r => r.Event);
        return set.AsEnumerable().Where(new Func<AttractionEntryRecord, bool>(match));
    }
}
