using DataAccess;
using DataAccess.Repository;
using Domain;
using DTO.Request;
using Exceptions;
using Microsoft.Data.Sqlite;
using Moq;
using Services;
using Services.Interfaces;
using ServicesTest.Context;

namespace ServicesTest;

[TestClass]
public class RewardServiceTest
{
    private SqliteConnection _connection = null!;
    private SqlContext _context = null!;

    private IUserRepository? _userRepo;
    private IRewardRepository? _rewardRepo;
    private IAttractionEntryRecordRepository? _entryRecordRepo;

    private ScoringService? _scoringService;
    private UserService? _userService;
    private RewardService? _rewardService;
    private Mock<IStrategyPluginLoader>? _mockPluginLoader;

    [TestInitialize]
    public void Setup()
    {
        (_context, _connection) = SqlContextFactory.CreateMemoryContext();
        _context.Database.EnsureCreated();

        _userRepo = new UserRepository(_context);
        _entryRecordRepo = new AttractionEntryRecordRepository(_context);
        _rewardRepo = new RewardRepository(_context);

        var strategies = new List<IScoringStrategy>
        {
            new AttractionTypeScoringStrategy(),
            new ComboScoringStrategy(),
            new SpecialEventScoringStrategy()
        };
        _mockPluginLoader = new Mock<IStrategyPluginLoader>();

        _mockPluginLoader.Setup(loader => loader.GetStrategies())
            .Returns(Enumerable.Empty<IScoringStrategy>());

        _scoringService = new ScoringService(strategies, _mockPluginLoader.Object);

        _userService = new UserService(_userRepo, _entryRecordRepo, _scoringService);
        _rewardService = new RewardService(_rewardRepo, _userRepo);

        Assert.IsNotNull(_scoringService);
        Assert.IsNotNull(_userService);
        Assert.IsNotNull(_rewardService);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Dispose();
    }

    [TestMethod]
    public void GetRewardsResponse()
    {
        var reward1 = new Reward("reward1", "desc", 10, 5);
        var reward2 = new Reward("reward2", "desc", 10, 5);
        _rewardService!.AddReward(reward1);
        _rewardService!.AddReward(reward2);

        Assert.AreEqual(_rewardService.GetRewards().Count(), 2);
    }

    [TestMethod]
    public void GetRewardById()
    {
        var reward = new Reward("reward", "desc", 10, 5);
        var id = _rewardService!.AddReward(reward);

        var rewardResponse = _rewardService!.GetRewardById(id);

        Assert.AreEqual(rewardResponse.Name, reward.Name);
        Assert.AreEqual(rewardResponse.Description, reward.Description);
        Assert.AreEqual(rewardResponse.Price, reward.Price);
        Assert.AreEqual(rewardResponse.Stock, reward.Stock);
        Assert.AreEqual(rewardResponse.RequiredLevel, null);
    }

    [TestMethod]
    public void GetRewardById_WithRequiredLevel()
    {
        var reward = new Reward("reward", "desc", 10, 5, MembershipLevel.Premium);
        var id = _rewardService!.AddReward(reward);

        var rewardResponse = _rewardService!.GetRewardById(id);

        Assert.AreEqual(rewardResponse.RequiredLevel, MembershipLevel.Premium.ToString());
    }

    [TestMethod]
    public void GetRewardById_ShouldThrowForNonExistentId()
    {
        var nonExistentId = Guid.NewGuid();
        Assert.ThrowsException<RewardNotFoundException>(() =>
                _rewardService!.GetRewardById(nonExistentId));
    }

    [TestMethod]
    public void AddReward_IsAvailableThroughRepo()
    {
        var reward = new Reward("reward", "desc", 10, 5);

        var id = _rewardService!.AddReward(reward);

        Assert.AreEqual(_rewardRepo!.Find(id), reward);
    }

    [TestMethod]
    public void AddRewardWithDTO_ThrowsOnInvalidMembershipLevel()
    {
        var rewardRequest = new CreateRewardRequest(
                "reward",
                "desc",
                10,
                5,
                "InvalidLevel");

        Assert.ThrowsException<InvalidRewardConditionsException>(() =>
                _rewardService!.AddReward(rewardRequest));
    }

    [TestMethod]
    public void AddRewardWithDTO_AddsCorrectMembershipLevel()
    {
        var membershipLevel = MembershipLevel.Premium;
        var rewardRequest = new CreateRewardRequest(
                "reward",
                "desc",
                10,
                5,
                membershipLevel.ToString());

        var id = _rewardService!.AddReward(rewardRequest);
        var reward = _rewardRepo!.Find(id)!;
        Assert.AreEqual(reward.Name, rewardRequest.Name);
        Assert.AreEqual(reward.Description, rewardRequest.Description);
        Assert.AreEqual(reward.Price, rewardRequest.Price);
        Assert.AreEqual(reward.Stock, rewardRequest.Stock);
        Assert.AreEqual(reward.RequiredLevel, membershipLevel);
    }

    [TestMethod]
    public void AddRewardWithDTO_AddsNullMembershipLevel()
    {
        var rewardRequest = new CreateRewardRequest(
                "reward",
                "desc",
                10,
                5,
                null);

        var id = _rewardService!.AddReward(rewardRequest);
        var reward = _rewardRepo!.Find(id)!;
        Assert.AreEqual(reward.Name, rewardRequest.Name);
        Assert.AreEqual(reward.Description, rewardRequest.Description);
        Assert.AreEqual(reward.Price, rewardRequest.Price);
        Assert.AreEqual(reward.Stock, rewardRequest.Stock);
        Assert.IsNull(reward.RequiredLevel);
    }

    [TestMethod]
    public void AssertUserCanPurchaseReward_DoesNotFail_WithFreeRewardWithoutRequiredLevel()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        var reward = new Reward("reward", "desc", 0, 5);

        RewardService.AssertUserCanPurchaseReward(user, reward);
    }

    [TestMethod]
    public void AssertUserCanPurchaseReward_Throws_WithFreeRewardWithoutRequiredLevelWithoutStock()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        var reward = new Reward("reward", "desc", 0, 0);

        Assert.ThrowsException<UserCannotPurchaseRewardException>(() =>
                RewardService.AssertUserCanPurchaseReward(user, reward));
    }

    [TestMethod]
    public void AssertUserCanPurchaseReward_Throws_WithFreeRewardWithRequiredLevelMismatch()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.Membership = MembershipLevel.Premium;

        var reward = new Reward("reward", "desc", 0, 5, MembershipLevel.Standard);

        Assert.ThrowsException<UserCannotPurchaseRewardException>(() =>
                RewardService.AssertUserCanPurchaseReward(user, reward));
    }

    [TestMethod]
    public void AssertUserCanPurchaseReward_Throws_WithCostlyRewardWithoutRequiredLevel()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.TotalPoints = 10;

        var reward = new Reward("reward", "desc", 15, 5);

        Assert.ThrowsException<UserCannotPurchaseRewardException>(() =>
                RewardService.AssertUserCanPurchaseReward(user, reward));
    }

    [TestMethod]
    public void PurchaseReward_Throws_WithCostlyRewardWithoutRequiredLevel()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.TotalPoints = 10;

        var reward = new Reward("reward", "desc", 15, 5);

        var userId = _userService!.AddUser(user);
        var rewardId = _rewardService!.AddReward(reward);

        Assert.ThrowsException<UserCannotPurchaseRewardException>(() =>
                _rewardService.PurchaseReward(userId, rewardId, DateTime.Now));
    }

    [TestMethod]
    public void RewardDecreasesStock_WhenUserPurchasesIt()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.TotalPoints = 20;

        var reward = new Reward("reward", "desc", 15, 5);
        var previousStock = reward.Stock;

        var userId = _userService!.AddUser(user);
        var rewardId = _rewardService!.AddReward(reward);
        _rewardService.PurchaseReward(userId, rewardId, DateTime.Now);

        Assert.AreEqual(reward.Stock, previousStock - 1);
    }

    [TestMethod]
    public void RewardDecreasesTotalPoints_WhenUserPurchasesIt()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.TotalPoints = 20;
        var previousPoints = user.VisitorProfile!.TotalPoints;

        var reward = new Reward("reward", "desc", 15, 5);

        var userId = _userService!.AddUser(user);
        var rewardId = _rewardService!.AddReward(reward);
        _rewardService.PurchaseReward(userId, rewardId, DateTime.Now);

        Assert.AreEqual(user.VisitorProfile!.TotalPoints, previousPoints - reward.Price);
    }

    [TestMethod]
    public void UserGetsReward_WhenPurchased()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password") { IsVisitor = true };
        user.VisitorProfile!.TotalPoints = 20;
        _ = user.VisitorProfile!.TotalPoints;

        var reward = new Reward("reward", "desc", 15, 5);

        var userId = _userService!.AddUser(user);
        var rewardId = _rewardService!.AddReward(reward);
        var now = DateTime.Now;

        _rewardService.PurchaseReward(userId, rewardId, now);

        var purchaseRecord = user.VisitorProfile!.PurchaseRecords.First();
        Assert.AreEqual(purchaseRecord.PurchaseTime, now);
        Assert.AreEqual(purchaseRecord.PurchasedReward, reward);
    }
}
