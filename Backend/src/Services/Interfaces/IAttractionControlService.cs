using DTO.Request;
using DTO.Response;

namespace Services.Interfaces;

public interface IAttractionControlService
{
    public void EnterByTicketOrNotManagement(Guid idRequest, Guid attractionId, DateTime date, bool byTicket);

    void LeaveAttraction(Guid userNfc, Guid attractionId);

    Guid BuyTicket(Guid userId, BuyTicketRequest request);

    IEnumerable<IdResponse> GetVisitors(Guid attractionId);

    int UseReportBetweenTwoDates(Guid attractionId, DateTime from, DateTime to);

    IEnumerable<TicketResponse> GetUserTickets(Guid userId);
}
