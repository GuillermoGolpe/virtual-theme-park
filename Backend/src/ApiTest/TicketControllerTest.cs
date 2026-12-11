using System.Security.Claims;

using Api.Controllers;
using DTO.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class TicketControllerTest
{
    private Mock<IAttractionControlService> _service = null!;
    private TicketController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _service = new Mock<IAttractionControlService>();
        _controller = new TicketController(_service.Object);
    }

    [TestMethod]
    public void BuyTicket_ReturnsCreated()
    {
        var userId = Guid.NewGuid();

        var userClaims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(userClaims);
        var claimsPrincipal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };

        var date = DateTime.Now;
        var request = new BuyTicketRequest(date);
        var result = _controller.BuyTicket(request);

        Assert.IsInstanceOfType<ObjectResult>(result.Result);
        var objectResult = result.Result as ObjectResult;
        Assert.AreEqual(StatusCodes.Status201Created, objectResult!.StatusCode);
        _service.Verify(s => s.BuyTicket(userId, request), Times.Once());
    }

    [TestMethod]
    public void GetTickets_CallsGetUserTickets()
    {
        var userId = Guid.NewGuid();

        var userClaims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(userClaims);
        var claimsPrincipal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };

        var date = DateTime.Now;
        var result = _controller.GetTickets();

        Assert.IsInstanceOfType<ObjectResult>(result.Result);
        var objectResult = result.Result as ObjectResult;
        Assert.AreEqual(StatusCodes.Status200OK, objectResult!.StatusCode);
        _service.Verify(s => s.GetUserTickets(userId), Times.Once());
    }
}
