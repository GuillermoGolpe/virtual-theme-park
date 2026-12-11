using System.Collections.Concurrent;
using System.Reflection;
using Services.Interfaces;

namespace Services;

public class StrategyPluginLoader : IStrategyPluginLoader
{
    private readonly string _pluginsPath;
    private readonly FileSystemWatcher _watcher;
    private static readonly Type _strategyInterface = typeof(IScoringStrategy);

    private readonly ConcurrentDictionary<string, IScoringStrategy> _cachedStrategies;

    public StrategyPluginLoader(string pluginsPath)
    {
        _pluginsPath = pluginsPath;

        if(!Directory.Exists(_pluginsPath))
        {
            Directory.CreateDirectory(_pluginsPath);
        }

        _cachedStrategies = new ConcurrentDictionary<string, IScoringStrategy>();
        Console.WriteLine($"[PluginLoader] Escaneando: {_pluginsPath}");

        RefreshCache();

        _watcher = new FileSystemWatcher(_pluginsPath)
        {
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,
            Filter = "*.dll",
            EnableRaisingEvents = true,
        };

        _watcher.Created += OnPluginChanged;
        _watcher.Changed += OnPluginChanged;
        _watcher.Deleted += OnPluginDeleted;
        Console.WriteLine("[PluginLoader] Vigilante de plugins iniciado.");
    }

    public IEnumerable<IScoringStrategy> GetStrategies()
    {
        return _cachedStrategies.Values;
    }

    private void OnPluginChanged(object sender, FileSystemEventArgs e)
    {
        _cachedStrategies.TryRemove(e.FullPath, out _);
        LoadStrategyFromFile(e.FullPath);
    }

    private void OnPluginDeleted(object sender, FileSystemEventArgs e)
    {
        Console.WriteLine($"[PluginLoader] Archivo detectado (eliminado): {e.Name}. Eliminando de caché...");
        _cachedStrategies.TryRemove(e.FullPath, out _);
    }

    private void RefreshCache()
    {
        var pluginFiles = Directory.GetFiles(_pluginsPath, "*.dll");
        foreach(var file in pluginFiles)
        {
            LoadStrategyFromFile(file);
        }
    }

    private void LoadStrategyFromFile(string dllPath)
    {
        try
        {
            var assembly = Assembly.LoadFrom(dllPath);

            var strategyTypes = assembly.GetTypes().Where(t =>
                _strategyInterface.IsAssignableFrom(t) && t is { IsInterface: false, IsAbstract: false });

            foreach(var type in strategyTypes)
            {
                if(Activator.CreateInstance(type) is IScoringStrategy strategy)
                {
                    _cachedStrategies[dllPath] = strategy;
                    Console.WriteLine($"[PluginLoader] Estrategia '{strategy.Name}' cargada desde {dllPath}");
                }
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine($"[PluginLoader] ERROR al cargar {dllPath}: {ex.Message}");
        }
    }

    public void Dispose()
    {
        _watcher?.Dispose();
    }
}
