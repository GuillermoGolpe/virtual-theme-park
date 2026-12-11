using DTO.Response;

namespace Services.Interfaces;

public interface ISystemConfigurationService
{
    DateTime GetConfigurationTime();

    void SetConfigurationTime(string value);

    string GetTimeInFormat();

    string GetActiveStrategy();

    void SetRankingStrategy(string strategy);

    public IEnumerable<GetStrategyResponse> GetAllStrategies();

    public IEnumerable<GetStrategyResponse> GetAllStrategiesOrActive(bool? active);
}
