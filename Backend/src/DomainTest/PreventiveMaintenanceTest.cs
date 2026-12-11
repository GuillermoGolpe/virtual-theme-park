using Domain;

namespace DomainTest;

[TestClass]
public class PreventiveMaintenanceTest
{
    [TestMethod]
    public void PreventiveMaintenanceConstructor()
    {
        var startDate = DateTime.Now;
        uint duration = 5;
        var description = "maintenance description";
        var attractionId = Guid.NewGuid();
        var maintenance = new PreventiveMaintenance(startDate, duration, description, attractionId);

        Assert.AreEqual(maintenance.StartDate, startDate);
        Assert.AreEqual(maintenance.Duration, duration);
        Assert.AreEqual(maintenance.Description, description);
        Assert.AreEqual(maintenance.AttractionId, attractionId);
    }

    [TestMethod]
    public void EmptyConstructor()
    {
        var maintenance = new PreventiveMaintenance();
        Assert.IsNotNull(maintenance);
    }
}
