using Domain;
using Services.Interfaces;

namespace ExternalStrategies;

public class HourlyRating : IScoringStrategy
{
    private const int BasePoints = 1;
    private const int BonusMultiplier = 2;
    private const int BonusHourStart = 14;
    private const int BonusHourEnd = 16;

    public string Name => "Segun horas";

    public int CalculatePoints(IEnumerable<AttractionEntryRecord> dailyUserRecords)
    {
        return dailyUserRecords
            .Where(record => record.PendingForRanking)
            .Sum(record =>
        {
            var points = BasePoints;

            if(record.DateTime.Hour >= BonusHourStart && record.DateTime.Hour < BonusHourEnd)
            {
                points *= BonusMultiplier;
            }

            return points;
        });
    }
}
