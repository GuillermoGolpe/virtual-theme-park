using Domain;

namespace DomainTest;

[TestClass]
public class SpecialEventTest
{
    [TestMethod]
    public void BasicConstructor()
    {
        var name = "Special Event 1";
        var additionalCost = 100.50m;
        var capacity = 200;
        var date = DateTime.Today;

        var @event = new SpecialEvent(name, additionalCost, capacity, date);

        Assert.AreEqual(@event.Id, Guid.Empty);
        Assert.AreEqual(@event.Name, name);
        Assert.AreEqual(@event.AdditionalCost, additionalCost);
        Assert.AreEqual(@event.RemainingTickets, capacity);
        Assert.AreEqual(@event.Date, date);
    }

    [TestMethod]
    public void NewSpecialEventHasNoAttractions()
    {
        var name = "Special Event 1";
        var additionalCost = 100.50m;
        var capacity = 200;
        var date = DateTime.Today;

        var @event = new SpecialEvent(name, additionalCost, capacity, date);

        Assert.AreEqual(@event.Attractions.Count(), 0);
    }

    [TestMethod]
    public void AddAttractionGrowsList()
    {
        var name = "Special Event 1";
        var additionalCost = 100.50m;
        var capacity = 200;
        var date = DateTime.Today;

        var @event = new SpecialEvent(name, additionalCost, capacity, date);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        @event.AddAttraction(attraction);
        Assert.AreEqual(@event.Attractions.Count(), 1);
    }

    [TestMethod]
    public void RemoveAttractionShrinksList()
    {
        var name = "Special Event 1";
        var additionalCost = 100.50m;
        var capacity = 200;
        var date = DateTime.Today;

        var @event = new SpecialEvent(name, additionalCost, capacity, date);

        var attraction = new Attraction(
            "Test",
            AttractionType.Rollercoaster,
            8,
            16,
            "Test description.");

        @event.AddAttraction(attraction);
        @event.RemoveAttraction(attraction.Id);
        Assert.AreEqual(@event.Attractions.Count(), 0);
    }

    [TestMethod]
    public void NameInitTest()
    {
        var specialEvent = new SpecialEvent("Event", 50, 100, DateTime.Now);
        Assert.AreEqual("Event", specialEvent.Name);
    }

    [TestMethod]
    public void AdditionalCostInitTest()
    {
        var specialEvent = new SpecialEvent("Event", 50, 100, DateTime.Now)
        {
            Name = "Event",
            AdditionalCost = 50,
            RemainingTickets = 100,
            Date = DateTime.Now
        };
        Assert.AreEqual(50, specialEvent.AdditionalCost);
    }

    [TestMethod]
    public void DateInitTest()
    {
        var expectedTime = DateTime.Now;
        var specialEvent = new SpecialEvent("Event", 50, 100, DateTime.Now)
        {
            Name = "Event",
            AdditionalCost = 50,
            RemainingTickets = 100,
            Date = expectedTime
        };
        Assert.AreEqual(expectedTime, specialEvent.Date);
    }
}
