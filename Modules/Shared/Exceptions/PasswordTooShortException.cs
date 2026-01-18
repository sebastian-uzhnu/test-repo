namespace FarmStore.Modules.Shared.Exceptions;

class PasswordTooShortException : Exception
{
    public PasswordTooShortException(string? message = "Password too short") : base(message)
    {
    }
}
