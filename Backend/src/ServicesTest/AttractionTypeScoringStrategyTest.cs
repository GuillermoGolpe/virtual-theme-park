using Domain;
using Services;

namespace ServicesTest;

[TestClass]
public class AttractionTypeScoringStrategyTest
{
    private readonly User _testUser = new("name", "lastName", "email@gmail.com", "password");

    [TestMethod]
    public void CalculatePoints_WithNoRecords_ReturnsZero()
    {
        var strategy = new AttractionTypeScoringStrategy();
        var records = new List<AttractionEntryRecord>();

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(0, points);
    }

    [TestMethod]
    public void CalculatePoints_ForRollercoaster_ReturnsCorrectPoints()
    {
        var strategy = new AttractionTypeScoringStrategy();
        var attraction = new Attraction("name", AttractionType.Rollercoaster, 18, 100, "description");
        var entry = new AttractionEntryRecord(_testUser, attraction, DateTime.Today);
        var records = new List<AttractionEntryRecord> { entry };

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(1, points);
    }

    [TestMethod]
    public void CalculatePoints_ForInvalidAttractionType_ReturnsZero()
    {
        var strategy = new AttractionTypeScoringStrategy();
        var attraction = new Attraction("name", (AttractionType)10, 18, 100, "description");
        var entry = new AttractionEntryRecord(_testUser, attraction, DateTime.Today);
        var records = new List<AttractionEntryRecord> { entry };

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(0, points);
    }

    [TestMethod]
    public void CalculatePoints_ForSimulator_ReturnsCorrectPoints()
    {
        var strategy = new AttractionTypeScoringStrategy();
        var attraction = new Attraction("name", AttractionType.Simulator, 18, 100, "description");
        var entry = new AttractionEntryRecord(_testUser, attraction, DateTime.Today);
        var records = new List<AttractionEntryRecord> { entry };

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(2, points);
    }

    [TestMethod]
    public void CalculatePoints_ForShow_ReturnsCorrectPoints()
    {
        var strategy = new AttractionTypeScoringStrategy();
        var attraction = new Attraction("name", AttractionType.Show, 18, 100, "description");
        var entry = new AttractionEntryRecord(_testUser, attraction, DateTime.Today);
        var records = new List<AttractionEntryRecord> { entry };

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(3, points);
    }

    [TestMethod]
    public void CalculatePoints_ForInteractiveZone_ReturnsCorrectPoints()
    {
        var strategy = new AttractionTypeScoringStrategy();
        var attraction = new Attraction("name", AttractionType.InteractiveZone, 18, 100, "description");
        var entry = new AttractionEntryRecord(_testUser, attraction, DateTime.Today);
        var records = new List<AttractionEntryRecord> { entry };

        var points = strategy.CalculatePoints(records);

        Assert.AreEqual(4, points);
    }
}
