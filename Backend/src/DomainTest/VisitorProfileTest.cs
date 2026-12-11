using Domain;
using Exceptions;

namespace DomainTest;
[TestClass]
public class VisitorProfileTest
{
    [TestMethod]
    public void EmptyConstructor()
    {
        var profile = new VisitorProfile();
        Assert.IsNull(profile.BirthDate);
        Assert.AreEqual(profile.Membership, MembershipLevel.Standard);
    }

    [TestMethod]
    public void AddTicket_GrowsList()
    {
        var profile = new VisitorProfile
        {
            BirthDate = new DateTime(1990, 1, 1),
            Membership = MembershipLevel.Premium
        };

        profile.AddTicket(new Ticket(DateTime.Now));
        Assert.AreEqual(profile.Tickets.Count, 1);
    }

    [TestMethod]
    public void AddReward_GrowsList()
    {
        var profile = new VisitorProfile
        {
            BirthDate = new DateTime(1990, 1, 1),
            Membership = MembershipLevel.Premium
        };

        profile.AddPurchase(DateTime.Now, new Reward("reward", "desc", 0, 0));
        Assert.AreEqual(profile.PurchaseRecords.Count, 1);
    }

    [TestMethod]
    public void CalculateAgeFromBirthDate()
    {
        var birthDate = new DateTime(1990, 1, 1);
        var profile = new VisitorProfile
        {
            BirthDate = birthDate
        };

        var calculatedAge = profile.GetAge();
        var actualAge = DateTime.Today.Year - birthDate.Year;
        if(birthDate.Date > DateTime.Today.AddYears(-actualAge))
        {
            actualAge--;
        }

        Assert.AreEqual(calculatedAge, actualAge);
    }

    [TestMethod]
    public void CalculateAge_WithoutBirthDate_ThrowsException()
    {
        var profile = new VisitorProfile();
        Assert.ThrowsException<NullBirthDateException>(() => profile.GetAge());
    }

    [TestMethod]
    public void GetAgeWhenHasNotBirthdayYetThisYear()
    {
        var today = DateTime.Today;
        var birthDate = new DateTime(today.Year - 30, today.Month + 1, today.Day);
        var profile = new VisitorProfile
        {
            BirthDate = birthDate
        };

        var calculatedAge = profile.GetAge();
        Assert.AreEqual(calculatedAge, 29);
    }

    [TestMethod]
    public void IdSetterTester()
    {
        var profile = new VisitorProfile();
        var newId = Guid.NewGuid();
        profile.Id = newId;
        Assert.AreEqual(profile.Id, newId);
    }

    [TestMethod]
    public void TicketsInitTester()
    {
        var profile = new VisitorProfile()
        {
            Tickets = []
        };
        Assert.IsNotNull(profile.Tickets);
        Assert.AreEqual(profile.Tickets.Count, 0);
    }
}
