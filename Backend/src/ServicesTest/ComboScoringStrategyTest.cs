using Domain;
using Services;

namespace ServicesTest;

[TestClass]
public class ComboScoringStrategyTest
{
    private readonly User _testUser = new("name", "lastName", "email@gmail.com", "password");
    private readonly Attraction _testAttraction = new("name", AttractionType.InteractiveZone, 18, 100, "description");

    [TestMethod]
    public void CalculatePoints_WithNoRecords_ReturnsZero()
    {
        var strategy = new ComboScoringStrategy();
        var records = new List<AttractionEntryRecord>();

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(0, points);
    }

    [TestMethod]
    public void CalculatePoints_WithRecordsOutsideTimeWindow_ReturnsOnlyBasePoints()
    {
        var strategy = new ComboScoringStrategy();
        var now = DateTime.Today;
        var records = new List<AttractionEntryRecord>
        {
            new(_testUser, _testAttraction, now.AddMinutes(0)),
            new(_testUser, _testAttraction, now.AddMinutes(11)),
            new(_testUser, _testAttraction, now.AddMinutes(22))
        };
        var expectedPoints = 3;

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(expectedPoints, points);
    }

    [TestMethod]
    public void CalculatePoints_WithRecordsInsideTimeWindow_AddsBonusPoints()
    {
        var strategy = new ComboScoringStrategy();
        var now = DateTime.Today;
        var records = new List<AttractionEntryRecord>
        {
            new(_testUser, _testAttraction, now.AddMinutes(0)),
            new(_testUser, _testAttraction, now.AddMinutes(5)),
            new(_testUser, _testAttraction, now.AddMinutes(10))
        };

        var expectedPoints = 3 + 5 + 5;

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(expectedPoints, points);
    }
}
