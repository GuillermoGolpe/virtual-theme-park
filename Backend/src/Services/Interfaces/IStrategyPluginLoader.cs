namespace Services.Interfaces;

public interface IStrategyPluginLoader : IDisposable
{
    IEnumerable<IScoringStrategy> GetStrategies();
}
