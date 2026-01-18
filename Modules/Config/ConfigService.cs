using FarmStore.Modules.Shared;

namespace FarmStore.Modules.Config;

public class ConfigService
{
    private readonly CsvFileRepository<ConfigEntity> _configRepository =
        new(
            DatabaseConfig.ConfigFilePath,
            ConfigCsvParser.ParseFromCsv
        );

    public ConfigEntity? GetByKey(string value)
    {
        var val = _configRepository.GetOneBy("Key", value);
        return val;
    }

    public void CreateOrUpdate(ConfigEntity config)
    {
        ConfigEntity configEntity = _configRepository.GetOneBy("Key", config.Key);

        if (!configEntity.IsValid()) _configRepository.Create(config.ToCsv());
        else _configRepository.Update(configEntity.Id, config.ToDictionary());
    }

    public void DeleteByKey(string key)
    {
        var configEntity = _configRepository.GetOneBy("Key", key);
        if (!configEntity.IsValid())
        {
            Console.WriteLine("Entity with given key not found: " + key);
            return;
        }

        _configRepository.DeleteById(configEntity.Id);
    }
}