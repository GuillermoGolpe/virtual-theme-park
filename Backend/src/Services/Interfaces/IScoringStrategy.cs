using Domain;

namespace Services.Interfaces;

public interface IScoringStrategy
{
    string Name { get; }

    int CalculatePoints(IEnumerable<AttractionEntryRecord> dailyUserRecords);

    public static void UpdateEntryRecord(
            AttractionEntryRecord record,
            int points,
            string strategy)
    {
        record.PointsAdded = points;
        record.StrategyUsed = strategy;
        record.PendingForRanking = false;
    }
}
