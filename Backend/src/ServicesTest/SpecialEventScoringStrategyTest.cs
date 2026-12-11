using Domain;
using Services;

namespace ServicesTest;

[TestClass]
public class SpecialEventScoringStrategyTest
{
    private readonly User _testUser = new("name", "lastName", "email@gmail.com", "password");
    private readonly Attraction _testAttraction = new("name", AttractionType.InteractiveZone, 18, 100, "description");
    private readonly SpecialEvent _specialEvent = new("event", 10, 100, DateTime.Today.AddHours(1));

    [TestMethod]
    public void CalculatePoints_WithNoRecords_ReturnsZero()
    {
        var strategy = new SpecialEventScoringStrategy();
        var records = new List<AttractionEntryRecord>();

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(0, points);
    }

    [TestMethod]
    public void CalculatePoints_WithNoEventRecords_ReturnsBasePoints()
    {
        var strategy = new SpecialEventScoringStrategy();
        var records = new List<AttractionEntryRecord>
        {
            new(_testUser, _testAttraction, DateTime.Today),
            new(_testUser, _testAttraction, DateTime.Today.AddMinutes(30))
        };
        var expectedPoints = 2;

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(expectedPoints, points);
    }

    [TestMethod]
    public void CalculatePoints_WithEventRecords_MultipliesPoints()
    {
        var strategy = new SpecialEventScoringStrategy();
        var recordWithEvent = new AttractionEntryRecord(_testUser, _testAttraction, DateTime.Today) { Event = _specialEvent };
        var recordWithoutEvent = new AttractionEntryRecord(_testUser, _testAttraction, DateTime.Today.AddMinutes(30));
        var records = new List<AttractionEntryRecord> { recordWithEvent, recordWithoutEvent };
        var expectedPoints = (1 * 3) + 1;

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(expectedPoints, points);
    }
}
