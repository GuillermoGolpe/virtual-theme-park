using Domain;

namespace Services.Interfaces;

public interface IScoringService
{
    int CalculatePoints(string strategyName, IEnumerable<AttractionEntryRecord> dailyUserRecords);

    IEnumerable<string> GetAvailableStrategyNames();
}
