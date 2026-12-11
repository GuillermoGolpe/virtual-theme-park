using System.Globalization;
using DataAccess;
using DataAccess.Repository;
using Exceptions;
using Microsoft.Data.Sqlite;
using Moq;
using Services;
using Services.Interfaces;
using ServicesTest.Context;

namespace ServicesTest;

[TestClass]
public class SystemConfigurationServiceTest
{
    private SqliteConnection _connection = null!;
    private SqlContext _context = null!;
    private ISystemConfigurationRepository _repository = null!;

    private ScoringService? _scoringService;
    private Mock<IStrategyPluginLoader>? _mockPluginLoader;

    private SystemConfigurationService _service = null!;

    private readonly string _byAttractionTypeName = "Segun tipo de atraccion";
    private readonly string _bySpecialEventName = "Segun evento especial";

    [TestInitialize]
    public void Setup()
    {
        (_context, _connection) = SqlContextFactory.CreateMemoryContext();
        _context.Database.EnsureCreated();

        _repository = new SystemConfigurationRepository(_context);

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

        _service = new SystemConfigurationService(_repository, _scoringService);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Dispose();
    }

    [TestMethod]
    public void GetTime_WhenDatabaseIsEmpty_ShouldReturnCurrentSystemTime()
    {
        var expectedTime = DateTime.Now;

        var result = _service.GetConfigurationTime();

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedTime.Date, result.Date);
        Assert.AreEqual(expectedTime.Hour, result.Hour);
        Assert.AreEqual(expectedTime.Minute, result.Minute);
    }

    [TestMethod]
    public void GetTime_WhenDatabaseIsFull_ShouldReturnLastSetTime()
    {
        const string customFormat = "yyyy-MM-ddTHH:mm";

        var previousTime = "2026-09-02T14:45";
        _service.SetConfigurationTime(previousTime);

        var expectedTime = "2026-10-01T16:15";
        var parsedExpectedTime = DateTime.ParseExact(
            expectedTime,
            customFormat,
            CultureInfo.InvariantCulture);
        _service.SetConfigurationTime(expectedTime);

        var result = _service.GetConfigurationTime();

        Assert.IsNotNull(result);
        Assert.AreEqual(parsedExpectedTime.Date, result.Date);
        Assert.AreEqual(parsedExpectedTime.Hour, result.Hour);
        Assert.AreEqual(parsedExpectedTime.Minute, result.Minute);
    }

    [TestMethod]
    public void SetTime_ShouldSaveNewTime()
    {
        var expectedTime = new DateTime(2026, 10, 31, 20, 30, 0);
        var expectedTimeString = "2026-10-31T20:30";

        _service.SetConfigurationTime(expectedTimeString);

        var result = _service.GetConfigurationTime();

        Assert.AreEqual(expectedTime.Date, result.Date);
        Assert.AreEqual(expectedTime.Hour, result.Hour);
        Assert.AreEqual(expectedTime.Minute, result.Minute);
    }

    [TestMethod]
    public void GetTime_InCustomFormat()
    {
        var setterTime = "2026-09-02T14:45";

        _service.SetConfigurationTime(setterTime);
        var result = _service.GetTimeInFormat();

        Assert.AreEqual(result, setterTime);
    }

    [TestMethod]
    public void SetTime_ToPreviousTime_ShouldThrow()
    {
        var setterTime = "2026-09-02T14:45";
        _service.SetConfigurationTime(setterTime);

        var previousTime = "2024-10-01T16:15";
        Assert.ThrowsException<InvalidTimeConfigurationException>(() => _service.SetConfigurationTime(previousTime));
    }

    [TestMethod]
    public void GetRankingStrategy_WhenDatabaseIsEmpty_ShouldReturnDefaultStrategy()
    {
        var expectedDefaultName = _byAttractionTypeName;

        var actualStrategyName = _service.GetActiveStrategy();

        Assert.AreEqual(expectedDefaultName, actualStrategyName);
    }

    [TestMethod]
    public void GetRankingStrategy_WhenDatabaseIsNotEmpty_ShouldReturnSetStrategy()
    {
        var strategyToSet = _bySpecialEventName;

        _service.SetRankingStrategy(strategyToSet);
        var actualStrategyName = _service.GetActiveStrategy();

        Assert.AreEqual(strategyToSet, actualStrategyName);
    }

    [TestMethod]
    public void SetRankingStrategy_WithInvalidName_ThrowsInvalidRankingStrategyException()
    {
        var invalidStrategyName = "InvalidStrategy";

        Assert.ThrowsException<InvalidRankingStrategyException>(() =>
        {
            _service.SetRankingStrategy(invalidStrategyName);
        });
    }

    [TestMethod]
    public void GetAllStrategies_ReturnsAllRegisteredStrategies()
    {
        var expectedCount = 3;

        var result = _service.GetAllStrategies();

        Assert.AreEqual(expectedCount, result.Count());
    }

    [TestMethod]
    public void GetAllStrategiesOrActive_WhenActiveIsFalse_ReturnsAllStrategies()
    {
        var expectedCount = 3;
        var result = _service.GetAllStrategiesOrActive(false);
        Assert.AreEqual(expectedCount, result.Count());
    }

    [TestMethod]
    public void GetAllStrategiesOrActive_WhenActiveIsNull_ReturnsAllStrategies()
    {
        var expectedCount = 3;
        var result = _service.GetAllStrategiesOrActive(null);
        Assert.AreEqual(expectedCount, result.Count());
    }

    [TestMethod]
    public void GetAllStrategiesOrActive_WhenActiveIsTrue_ReturnsOnlyActiveStrategy()
    {
        var result = _service.GetAllStrategiesOrActive(true);

        Assert.AreEqual(1, result.Count());
    }
}
