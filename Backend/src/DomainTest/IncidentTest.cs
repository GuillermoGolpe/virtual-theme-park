using Domain;

namespace DomainTest;

[TestClass]
public class IncidentTest
{
    private static readonly DateTime TestStartTime = new DateTime(2025, 10, 27, 12, 0, 0);

    [TestMethod]
    public void BasiConstructor()
    {
        var attractionId = Guid.NewGuid();
        var incident = new Incident(attractionId, "test value", TestStartTime, false);

        Assert.AreEqual(incident.AttractionId, attractionId);
        Assert.AreEqual("test value", incident.Value);
        Assert.AreEqual(incident.Start, TestStartTime);
        Assert.AreEqual(incident.IsMaintenance, false);
    }

    [TestMethod]
    public void SetFinishTime_Sets()
    {
        var incident = new Incident(Guid.NewGuid(), "test value", TestStartTime, false);
        var finish = TestStartTime.AddDays(1);
        incident.Finish = finish;

        Assert.AreEqual(incident.Finish, finish);
    }

    [TestMethod]
    public void IncidentIsActive_TrueWhenNoFinishTime()
    {
        var incident = new Incident(Guid.NewGuid(), "test value", TestStartTime, false);
        Assert.IsNull(incident.Finish);
        Assert.IsTrue(incident.IsActive(TestStartTime.AddHours(1)));
    }

    [TestMethod]
    public void IncidentIsActive_False_WhenAfterFinishTime()
    {
        var incident = new Incident(Guid.NewGuid(), "test value", TestStartTime, false);
        incident.Finish = TestStartTime.AddDays(1);

        var isActive = incident.IsActive(TestStartTime.AddDays(2));

        Assert.IsFalse(isActive);
    }

    [TestMethod]
    public void IncidentIsActive_True_WhenInTimeGap()
    {
        var incident = new Incident(Guid.NewGuid(), "test value", TestStartTime, false);
        incident.Finish = TestStartTime.AddDays(1);

        var isActive = incident.IsActive(TestStartTime.AddHours(1));

        Assert.IsTrue(isActive);
    }

    [TestMethod]
    public void IncidentIsActive_False_WhenBeforeStartTime()
    {
        var incident = new Incident(Guid.NewGuid(), "test value", TestStartTime, false);
        incident.Finish = TestStartTime.AddDays(1);

        var isActive = incident.IsActive(TestStartTime.AddDays(-1));

        Assert.IsFalse(isActive);
    }

    [TestMethod]
    public void IncidentIsActive_True_WhenAtExactStartTime()
    {
        var incident = new Incident(Guid.NewGuid(), "test value", TestStartTime, false);
        incident.Finish = TestStartTime.AddDays(1);

        Assert.IsTrue(incident.IsActive(TestStartTime));
    }

    [TestMethod]
    public void IncidentIsActive_False_WhenAtExactFinishTime()
    {
        var incident = new Incident(Guid.NewGuid(), "test value", TestStartTime, false);
        var finishTime = TestStartTime.AddDays(1);
        incident.Finish = finishTime;

        Assert.IsFalse(incident.IsActive(finishTime));
    }

    [TestMethod]
    public void IncidentIsActive_False_WhenAfterFinishTimeAndBeforeStartTime()
    {
        var incident = new Incident(Guid.NewGuid(), "test value", TestStartTime, false);
        var finishTime = TestStartTime.AddDays(-2);
        incident.Finish = finishTime;

        Assert.IsFalse(incident.IsActive(TestStartTime.AddDays(-1)));
    }

    [TestMethod]
    public void IncidentIsActive_True_WhenFinishIsNull_AndBeforeStartTime()
    {
        var incident = new Incident(Guid.NewGuid(), "test value", TestStartTime, false);
        var isActive = incident.IsActive(TestStartTime.AddHours(-1));

        Assert.IsTrue(isActive);
    }
}
