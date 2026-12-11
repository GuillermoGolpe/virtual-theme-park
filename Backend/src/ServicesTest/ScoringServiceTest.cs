using Domain;
using Moq;
using Services;
using Services.Interfaces;

namespace ServicesTest;

[TestClass]
public class ScoringServiceTests
{
    private Mock<IStrategyPluginLoader>? _mockPluginLoader;
    private List<IScoringStrategy>? _staticStrategies;
    private List<IScoringStrategy>? _dynamicStrategies;

    private Mock<IScoringStrategy>? _mockStaticStrategy;
    private Mock<IScoringStrategy>? _mockDynamicStrategy;
    private Mock<IScoringStrategy>? _mockCollisionStrategy;

    private ScoringService? _scoringService;

    private readonly IEnumerable<AttractionEntryRecord> _dummyRecords = [];

    [TestInitialize]
    public void Setup()
    {
        _mockPluginLoader = new Mock<IStrategyPluginLoader>();

        _staticStrategies = [];
        _dynamicStrategies = [];

        _mockStaticStrategy = new Mock<IScoringStrategy>();
        _mockStaticStrategy.Setup(s => s.Name).Returns("StaticStrategy");
        _mockStaticStrategy.Setup(s => s.CalculatePoints(It.IsAny<IEnumerable<AttractionEntryRecord>>()))
                           .Returns(10);

        _mockDynamicStrategy = new Mock<IScoringStrategy>();
        _mockDynamicStrategy.Setup(s => s.Name).Returns("DynamicStrategy");
        _mockDynamicStrategy.Setup(s => s.CalculatePoints(It.IsAny<IEnumerable<AttractionEntryRecord>>()))
                            .Returns(20);

        _mockCollisionStrategy = new Mock<IScoringStrategy>();
        _mockCollisionStrategy.Setup(s => s.Name).Returns("StaticStrategy");
        _mockCollisionStrategy.Setup(s => s.CalculatePoints(It.IsAny<IEnumerable<AttractionEntryRecord>>()))
                               .Returns(99);
    }

    private void CreateService()
    {
        _mockPluginLoader!.Setup(loader => loader.GetStrategies())
                         .Returns(_dynamicStrategies!);

        _scoringService = new ScoringService(_staticStrategies!, _mockPluginLoader.Object);
    }

    [TestMethod]
    public void GetAvailableStrategyNames_ReturnsCombinedList_WhenBothSourcesHaveStrategies()
    {
        _staticStrategies!.Add(_mockStaticStrategy!.Object);
        _dynamicStrategies!.Add(_mockDynamicStrategy!.Object);
        CreateService();

        var names = _scoringService!.GetAvailableStrategyNames().ToList();

        Assert.IsTrue(names.Count == 2 && names.Contains("StaticStrategy") && names.Contains("DynamicStrategy"));
    }

    [TestMethod]
    public void GetAvailableStrategyNames_ReturnsOnlyStatic_WhenLoaderIsEmpty()
    {
        _staticStrategies!.Add(_mockStaticStrategy!.Object);
        CreateService();

        var names = _scoringService!.GetAvailableStrategyNames().ToList();

        Assert.IsTrue(names.Count == 1 && names.First() == "StaticStrategy");
    }

    [TestMethod]
    public void GetAvailableStrategyNames_ReturnsOnlyDynamic_WhenStaticIsEmpty()
    {
        _dynamicStrategies!.Add(_mockDynamicStrategy!.Object);
        CreateService();

        var names = _scoringService!.GetAvailableStrategyNames().ToList();

        Assert.IsTrue(names.Count == 1 && names.First() == "DynamicStrategy");
    }

    [TestMethod]
    public void GetAvailableStrategyNames_StaticStrategyWins_OnNameCollision()
    {
        _staticStrategies!.Add(_mockStaticStrategy!.Object);
        _dynamicStrategies!.Add(_mockCollisionStrategy!.Object);
        CreateService();

        var names = _scoringService!.GetAvailableStrategyNames().ToList();

        Assert.IsTrue(names.Count == 1 && names.First() == "StaticStrategy");
    }

    [TestMethod]
    public void CalculatePoints_CallsStaticStrategy_WhenStaticWinsCollision()
    {
        _staticStrategies!.Add(_mockStaticStrategy!.Object);
        _dynamicStrategies!.Add(_mockCollisionStrategy!.Object);
        CreateService();

        var points = _scoringService!.CalculatePoints("StaticStrategy", _dummyRecords);

        Assert.IsTrue(points == 10);
    }

    [TestMethod]
    public void CalculatePoints_CallsCorrectStaticStrategy()
    {
        _staticStrategies!.Add(_mockStaticStrategy!.Object);
        CreateService();

        var points = _scoringService!.CalculatePoints("StaticStrategy", _dummyRecords);

        Assert.IsTrue(points == 10);
    }

    [TestMethod]
    public void CalculatePoints_CallsCorrectDynamicStrategy()
    {
        _dynamicStrategies!.Add(_mockDynamicStrategy!.Object);
        CreateService();

        var points = _scoringService!.CalculatePoints("DynamicStrategy", _dummyRecords);

        Assert.IsTrue(points == 20);
    }

    [TestMethod]
    public void CalculatePoints_ThrowsKeyNotFound_ForMissingStrategy()
    {
        CreateService();

        Assert.ThrowsException<KeyNotFoundException>(() =>
        {
            _scoringService!.CalculatePoints("NonExistentStrategy", _dummyRecords);
        });
    }

    [TestMethod]
    public void CalculatePoints_IsCaseInsensitive()
    {
        _staticStrategies!.Add(_mockStaticStrategy!.Object);
        CreateService();

        var points = _scoringService!.CalculatePoints("sTaTicStRaTeGy", _dummyRecords);

        Assert.IsTrue(points == 10);
    }
}
