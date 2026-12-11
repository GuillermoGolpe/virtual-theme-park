using System.Security.Claims;

using Api.Controllers;
using DTO.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class RewardControllerTest
{
    private Mock<IRewardService> _rewardService = null!;
    private Mock<ISystemConfigurationService> _configService = null!;
    private RewardController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _rewardService = new Mock<IRewardService>();
        _configService = new Mock<ISystemConfigurationService>();
        _controller = new RewardController(
                _rewardService.Object,
                _configService.Object);
    }

    [TestMethod]
    public void GetReward_CallsGetRewardById()
    {
        var rewardId = Guid.NewGuid();
        _controller.GetReward(rewardId);
        _rewardService.Verify(s => s.GetRewardById(rewardId), Times.Once());
    }

    [TestMethod]
    public void GetRewards_CallsGetRewards()
    {
        var rewardId = Guid.NewGuid();
        _controller.GetRewards();
        _rewardService.Verify(s => s.GetRewards(), Times.Once());
    }

    [TestMethod]
    public void AddReward_CallsAddReward()
    {
        var rewardRequest = new CreateRewardRequest("reward", "desc", 5, 5, null);
        _controller.AddReward(rewardRequest);
        _rewardService.Verify(s => s.AddReward(rewardRequest), Times.Once());
    }

    [TestMethod]
    public void PurchaseReward_CallsPurchaseReward()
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

        var request = new ModifyUserRequest(
                "name",
                "lastName",
                "password2",
                DateTime.Today);

        var now = DateTime.Now;
        _configService.Setup(s => s.GetConfigurationTime()).Returns(now);

        var rewardId = Guid.NewGuid();
        _controller.PurchaseReward(rewardId);
        _rewardService.Verify(s =>
                s.PurchaseReward(userId, rewardId, now), Times.Once());
    }
}
