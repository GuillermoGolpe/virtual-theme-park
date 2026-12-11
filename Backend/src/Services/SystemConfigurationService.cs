using System.Globalization;
using DataAccess.Repository;
using DTO.Response;
using Exceptions;
using Services.Interfaces;

namespace Services;

public class SystemConfigurationService(
    ISystemConfigurationRepository repo,
    IScoringService scoringService) : ISystemConfigurationService
{
    private readonly ISystemConfigurationRepository _repository = repo;
    private readonly IScoringService _scoringService = scoringService;
    private IEnumerable<string> ValidStrategyNames
    {
        get
        {
            return _scoringService.GetAvailableStrategyNames();
        }
    }

    private const string RankingStrategyKey = "RankingStrategy";
    private const string SystemTimeKey = "SystemTime";
    private const string TimeFormat = "yyyy-MM-ddTHH:mm";
    private const string DefaultStrategyName = "Segun tipo de atraccion";

    public DateTime GetConfigurationTime()
    {
        var value = _repository.GetConfig(SystemTimeKey);
        return value is null ? DateTime.Now : DateTime.Parse(value);
    }

    public void SetConfigurationTime(string value)
    {
        var parsedDateTime = StringToDateTime(value);
        IsPreviousDateTime(parsedDateTime);
        _repository.SetConfig(SystemTimeKey, parsedDateTime.ToString());
    }

    public string GetTimeInFormat()
    {
        var dbRetrievedTime = GetConfigurationTime();
        return FormDateTimeToDateFormatString(dbRetrievedTime);
    }

    public string GetActiveStrategy()
    {
        var strategyNameFromDb = _repository.GetConfig(RankingStrategyKey);

        if(!ValidStrategyNames.Any(name => strategyNameFromDb == name))
        {
            SetRankingStrategy(DefaultStrategyName);
            strategyNameFromDb = null;
        }

        return string.IsNullOrEmpty(strategyNameFromDb) ? DefaultStrategyName : strategyNameFromDb;
    }

    public void SetRankingStrategy(string strategyName)
    {
        if(!ValidStrategyNames.Contains(strategyName, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidRankingStrategyException($"La estrategia '{strategyName}' no es válida.");
        }

        _repository.SetConfig(RankingStrategyKey, strategyName);
    }

    public IEnumerable<GetStrategyResponse> GetAllStrategies()
    {
        return ValidStrategyNames.Select(name => new GetStrategyResponse(name));
    }

    public IEnumerable<GetStrategyResponse> GetAllStrategiesOrActive(bool? active)
    {
        if(active is false or null)
        {
            return GetAllStrategies();
        }

        var result = new GetStrategyResponse(GetActiveStrategy());
        return [result];
    }

    private DateTime StringToDateTime(string value)
    {
        return DateTime.ParseExact(value, TimeFormat, CultureInfo.InvariantCulture);
    }

    private void IsPreviousDateTime(DateTime newTime)
    {
        if(newTime < GetConfigurationTime())
        {
            throw new InvalidTimeConfigurationException("Cant set time to a previous value");
        }
    }

    private string FormDateTimeToDateFormatString(DateTime value)
    {
        return value.ToString(TimeFormat, CultureInfo.InvariantCulture);
    }
}
