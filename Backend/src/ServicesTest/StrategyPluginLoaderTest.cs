using Services;
using Services.Interfaces;

namespace ServicesTest;

[TestClass]
public class StrategyPluginLoaderTests
{
    private string? _pluginsDir;
    private string? _validPluginSource;
    private string? _otherValidDllSource;
    private StrategyPluginLoader? _loader;

    [TestInitialize]
    public void Setup()
    {
        var baseDir = AppContext.BaseDirectory;
        _pluginsDir = Path.Combine(baseDir, "TestPlugins_" + Guid.NewGuid().ToString("N"));

        _validPluginSource = Path.Combine(baseDir, "ExternalStrategies.dll");
        _otherValidDllSource = Path.Combine(baseDir, "Moq.dll");

        Assert.IsTrue(File.Exists(_validPluginSource));
        Assert.IsTrue(File.Exists(_otherValidDllSource));
    }

    [TestCleanup]
    public void Cleanup()
    {
        _loader?.Dispose();

        if(Directory.Exists(_pluginsDir))
        {
            try
            {
                Directory.Delete(_pluginsDir, true);
            }
            catch(Exception)
            {
                Thread.Sleep(100);
                Directory.Delete(_pluginsDir, true);
            }
        }
    }

    private bool WaitForCacheUpdate(Func<bool> condition, int maxRetries = 10)
    {
        var retries = 0;
        while(!condition() && retries < maxRetries)
        {
            Thread.Sleep(100);
            retries++;
        }

        return condition();
    }

    [TestMethod]
    public void Constructor_CreatesDirectory_WhenItDoesNotExist()
    {
        _loader = new StrategyPluginLoader(_pluginsDir!);
        Assert.IsTrue(Directory.Exists(_pluginsDir));
    }

    [TestMethod]
    public void Constructor_LoadsExistingPlugins_WhenDirectoryExists()
    {
        Directory.CreateDirectory(_pluginsDir!);
        File.Copy(_validPluginSource!, Path.Combine(_pluginsDir!, "plugin1.dll"));

        _loader = new StrategyPluginLoader(_pluginsDir!);
        var strategies = _loader.GetStrategies().ToList();

        Assert.IsTrue(strategies.Count == 1 && strategies.First().Name == "Segun horas");
    }

    [TestMethod]
    public void Constructor_LoadsNothing_WhenDirectoryIsEmpty()
    {
        Directory.CreateDirectory(_pluginsDir!);

        _loader = new StrategyPluginLoader(_pluginsDir!);
        IEnumerable<IScoringStrategy> strategies = _loader.GetStrategies();

        Assert.IsFalse(strategies.Any());
    }

    [TestMethod]
    public void Watcher_DetectsNewPlugin_DynamicallyLoadsStrategy()
    {
        Directory.CreateDirectory(_pluginsDir!);
        _loader = new StrategyPluginLoader(_pluginsDir!);
        var targetPath = Path.Combine(_pluginsDir!, "newplugin.dll");

        File.Copy(_validPluginSource!, targetPath);

        var loaded = WaitForCacheUpdate(() => _loader.GetStrategies().Count() == 1);
        Assert.IsTrue(loaded && _loader.GetStrategies().First().Name == "Segun horas");
    }

    [TestMethod]
    public void Watcher_DetectsChangedPlugin_ReloadsStrategy()
    {
        Directory.CreateDirectory(_pluginsDir!);
        var targetPath = Path.Combine(_pluginsDir!, "plugin.dll");
        File.Copy(_validPluginSource!, targetPath);
        _loader = new StrategyPluginLoader(_pluginsDir!);

        WaitForCacheUpdate(() => _loader.GetStrategies().Count() == 1);
        Thread.Sleep(100);

        File.Copy(_otherValidDllSource!, targetPath, true);

        var reloaded = WaitForCacheUpdate(() => !_loader.GetStrategies().Any());
        Assert.IsTrue(reloaded);
    }

    [TestMethod]
    public void Watcher_DetectsDeletedPlugin_DynamicallyUnloadsStrategy()
    {
        Directory.CreateDirectory(_pluginsDir!);
        var targetPath = Path.Combine(_pluginsDir!, "plugin.dll");
        File.Copy(_validPluginSource!, targetPath);
        _loader = new StrategyPluginLoader(_pluginsDir!);

        WaitForCacheUpdate(() => _loader.GetStrategies().Count() == 1);

        File.Delete(targetPath);

        var unloaded = WaitForCacheUpdate(() => !_loader.GetStrategies().Any());
        Assert.IsTrue(unloaded);
    }

    [TestMethod]
    public void Watcher_DetectsRenamedPlugin_ReloadsCache()
    {
        Directory.CreateDirectory(_pluginsDir!);
        var oldPath = Path.Combine(_pluginsDir!, "old.dll");
        var newPath = Path.Combine(_pluginsDir!, "new.dll");
        File.Copy(_validPluginSource!, oldPath);
        _loader = new StrategyPluginLoader(_pluginsDir!);

        WaitForCacheUpdate(() => _loader.GetStrategies().Count() == 1);

        File.Move(oldPath, newPath);

        var reloaded = WaitForCacheUpdate(() =>
            _loader.GetStrategies().Count() == 1 &&
            _loader.GetStrategies().First().Name == "Segun horas");
        Assert.IsTrue(reloaded);
    }

    [TestMethod]
    public void LoadStrategy_CatchesException_WhenFileIsInvalid()
    {
        Directory.CreateDirectory(_pluginsDir!);
        var invalidPath = Path.Combine(_pluginsDir!, "invalid.dll");
        File.WriteAllText(invalidPath, "Esto no es un DLL válido");

        _loader = new StrategyPluginLoader(_pluginsDir!);
        IEnumerable<IScoringStrategy> strategies = _loader.GetStrategies();

        Assert.IsFalse(strategies.Any());
    }

    [TestMethod]
    public void LoadStrategy_LoadsNothing_WhenDllContainsNoStrategies()
    {
        Directory.CreateDirectory(_pluginsDir!);
        var validDllPath = Path.Combine(_pluginsDir!, "Moq.dll");
        File.Copy(_otherValidDllSource!, validDllPath);

        _loader = new StrategyPluginLoader(_pluginsDir!);
        IEnumerable<IScoringStrategy> strategies = _loader.GetStrategies();

        Assert.IsFalse(strategies.Any());
    }

    [TestMethod]
    public void Dispose_CanBeCalled_WithoutCrashing()
    {
        Directory.CreateDirectory(_pluginsDir!);
        _loader = new StrategyPluginLoader(_pluginsDir!);

        _loader.Dispose();
        _loader.Dispose();

        Assert.IsTrue(true);
    }
}
