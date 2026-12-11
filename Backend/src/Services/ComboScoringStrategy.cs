using Domain;
using Services.Interfaces;

namespace Services;

public class ComboScoringStrategy : IScoringStrategy
{
    private const int ComboBasePoints = 1;
    private const int ComboTimeWindowInMinutes = 10;
    private const int ComboBonusPoints = 5;

    public string Name => "Segun Combo";

    public int CalculatePoints(IEnumerable<AttractionEntryRecord> dailyUserRecords)
    {
        if(!dailyUserRecords.Any())
        {
            return 0;
        }

        var points = 0;
        var recordsSorted = dailyUserRecords.OrderBy(r => r.DateTime);
        var previousRecordDate = recordsSorted.First().DateTime.AddMinutes(-ComboTimeWindowInMinutes);

        foreach(var record in recordsSorted)
        {
            if(record.PendingForRanking)
            {
                points += ComboBasePoints;

                var timeSinceLast = record.DateTime - previousRecordDate;
                if(timeSinceLast.TotalMinutes < ComboTimeWindowInMinutes)
                {
                    points += ComboBonusPoints;
                }

                IScoringStrategy.UpdateEntryRecord(record, points, Name);
            }

            previousRecordDate = record.DateTime;
        }

        return points;
    }
}
