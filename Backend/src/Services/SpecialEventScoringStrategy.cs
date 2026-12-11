using Domain;
using Services.Interfaces;

namespace Services;

public class SpecialEventScoringStrategy : IScoringStrategy
{
    private const int SpecialEventBasePoints = 1;
    private const int SpecialEventMultiplier = 3;

    public string Name => "Segun evento especial";

    public int CalculatePoints(IEnumerable<AttractionEntryRecord> dailyUserRecords)
    {
        return dailyUserRecords
            .Where(record => record.PendingForRanking)
            .Sum(record =>
            {
                var points = SpecialEventBasePoints * (record.Event != null ? SpecialEventMultiplier : 1);
                IScoringStrategy.UpdateEntryRecord(record, points, Name);
                return points;
            });
    }
}
