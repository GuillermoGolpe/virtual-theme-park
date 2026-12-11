using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repository;

public class SystemConfigurationRepository(DbContext context) : ISystemConfigurationRepository
{
    private readonly DbContext _context = context;

    public string? GetConfig(string key)
    {
        var config = _context.Set<SystemConfiguration>().FirstOrDefault(s => s.Key == key);
        return config?.Value;
    }

    public void SetConfig(string key, string value)
    {
        var config = _context.Set<SystemConfiguration>().FirstOrDefault(s => s.Key == key);
        if(config == null)
        {
            config = new SystemConfiguration
            {
                Id = Guid.NewGuid(),
                Key = key,
                Value = value
            };
            _context.Set<SystemConfiguration>().Add(config);
        }
        else
        {
            config.Value = value;
            _context.Set<SystemConfiguration>().Update(config);
        }

        _context.SaveChanges();
    }
}
