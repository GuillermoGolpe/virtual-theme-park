using Domain;
using Services.Interfaces;

namespace Services;

public class AttractionTypeScoringStrategy : IScoringStrategy
{
    public string Name => "Segun tipo de atraccion";

    public int CalculatePoints(IEnumerable<AttractionEntryRecord> dailyUserRecords)
    {
        return dailyUserRecords
            .Where(record => record.PendingForRanking)
            .Sum(record =>
            {
                var points = PointsForAttractionType(record.Attraction!.Type);
                IScoringStrategy.UpdateEntryRecord(record, points, Name);
                return points;
            });
    }

    private static int PointsForAttractionType(AttractionType type) =>
        type switch
        {
            AttractionType.Rollercoaster => 1,
            AttractionType.Simulator => 2,
            AttractionType.Show => 3,
            AttractionType.InteractiveZone => 4,
            _ => 0,
        };
}
