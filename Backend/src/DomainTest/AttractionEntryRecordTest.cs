using Domain;

namespace DomainTest;
[TestClass]
public class AttractionEntryRecordTest
{
    [TestMethod]
    public void BasicConstructor()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var attraction = new Attraction(
                "name",
                AttractionType.Rollercoaster,
                18,
                100,
                "description");
        var entry = new AttractionEntryRecord(
                user,
                attraction,
                DateTime.Today);

        Assert.AreEqual(entry.User, user);
        Assert.AreEqual(entry.Attraction, attraction);
        Assert.AreEqual(entry.DateTime, DateTime.Today);
    }

    [TestMethod]
    public void HasSpecialEventDefaultNull()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var attraction = new Attraction(
                "name",
                AttractionType.Rollercoaster,
                18,
                100,
                "description");
        var entry = new AttractionEntryRecord(
                user,
                attraction,
                DateTime.Today);

        Assert.IsNull(entry.Event);
    }

    [TestMethod]
    public void HasPendingForRankingDefaultTrue()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var attraction = new Attraction(
                "name",
                AttractionType.Rollercoaster,
                18,
                100,
                "description");
        var entry = new AttractionEntryRecord(
                user,
                attraction,
                DateTime.Today);

        Assert.IsTrue(entry.PendingForRanking);
    }

    [TestMethod]
    public void SetterIdTest()
    {
        var id = Guid.NewGuid();
        var entry = new AttractionEntryRecord();
        entry.Id = id;

        Assert.AreEqual(entry.Id, id);
    }

    [TestMethod]
    public void AttractionEntryRecord_NullConstructor()
    {
        var entry = new AttractionEntryRecord();
        Assert.IsNotNull(entry);
    }
}
