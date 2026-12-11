namespace DataAccess.Repository;

public interface ISystemConfigurationRepository
{
    string? GetConfig(string key);

    void SetConfig(string key, string value);
}
