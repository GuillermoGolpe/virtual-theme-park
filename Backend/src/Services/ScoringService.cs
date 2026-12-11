using System.Collections.Concurrent;
using Domain;
using Services.Interfaces;

namespace Services;

public class ScoringService : IScoringService
{
    private readonly ConcurrentDictionary<string, IScoringStrategy> _strategies;

    public ScoringService(
        IEnumerable<IScoringStrategy> staticStrategies,
        IStrategyPluginLoader pluginLoader)
    {
        _strategies = new ConcurrentDictionary<string, IScoringStrategy>(StringComparer.OrdinalIgnoreCase);

        foreach(var strategy in staticStrategies)
        {
            _strategies.TryAdd(strategy.Name, strategy);
        }

        var dynamicStrategies = pluginLoader.GetStrategies();
        foreach(var strategy in dynamicStrategies)
        {
            _strategies.TryAdd(strategy.Name, strategy);
        }
    }

    public int CalculatePoints(string strategyName, IEnumerable<AttractionEntryRecord> dailyUserRecords)
    {
        if(_strategies.TryGetValue(strategyName, out var strategy))
        {
            return strategy.CalculatePoints(dailyUserRecords);
        }

        throw new KeyNotFoundException($"Estrategia de puntuación '{strategyName}' no encontrada.");
    }

    public IEnumerable<string> GetAvailableStrategyNames()
    {
        return _strategies.Keys.OrderBy(name => name);
    }
}
