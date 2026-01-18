using FarmStore.Modules.User.Entities;

namespace FarmStore.Modules.User;

public static class UserCsvParser
{
    private const string DefaultValue = "-";

    public static UserEntity Parse(string line)
    {
        string[] parts = line.Split(',');

        // Try parsing the ID
        int.TryParse(parts.ElementAtOrDefault(0), out var id);

        var user = new UserEntity(
            id,
            parts.ElementAtOrDefault(1) ?? DefaultValue,
            parts.ElementAtOrDefault(2) ?? DefaultValue,
            parts.ElementAtOrDefault(3) ?? DefaultValue,
            parts.ElementAtOrDefault(4) ?? DefaultValue,
            parts.ElementAtOrDefault(5) ?? DefaultValue
        );

        user.DateCreated = parts.ElementAtOrDefault(6) ?? DefaultValue;
        user.LastLogin = parts.ElementAtOrDefault(7) ?? DefaultValue;

        return user;
    }
}