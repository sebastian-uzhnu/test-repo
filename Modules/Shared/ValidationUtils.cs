namespace FarmStore.Modules.Shared;

public static class ValidationUtils
{
    public static bool IsValidEmail(string value)
    {
        if (!value.Contains('@')) return false;

        return true;
    }

    public static bool IsValidPassword(string userPassword)
    {
        return userPassword.Length >= 6;
    }
}