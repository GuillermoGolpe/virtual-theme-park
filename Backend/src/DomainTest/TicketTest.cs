using Domain;

namespace DomainTest;

[TestClass]
public class TicketTest
{
    [TestMethod]
    public void BasicConstructor()
    {
        var visitDate = DateTime.Today;
        var ticket = new Ticket(visitDate);
        Assert.AreEqual(ticket.QRCode, Guid.Empty);
        Assert.AreEqual(ticket.VisitDate, visitDate);
    }

    [TestMethod]
    public void ConstructorForSpecialEventAdmissionTicket()
    {
        var visitDate = DateTime.Today;
        var specialEvent = new SpecialEvent("name", 10.0m, 10, DateTime.Today);
        var ticket = new Ticket(visitDate, specialEvent);
        Assert.AreEqual(ticket.QRCode, Guid.Empty);
        Assert.AreEqual(ticket.VisitDate, visitDate);
        Assert.AreEqual(ticket.SpecialEvent, specialEvent);
    }

    [TestMethod]
    public void QRInitTester()
    {
        var visitDate = DateTime.Today;
        var ticket = new Ticket(visitDate)
        {
            VisitDate = visitDate,
            QRCode = Guid.NewGuid()
        };
        Assert.AreNotEqual(ticket.QRCode, Guid.Empty);
    }
}
