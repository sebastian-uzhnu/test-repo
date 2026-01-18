namespace FarmStore.Modules.Shared.Exceptions;

class InvalidEmailException : Exception
{
    public InvalidEmailException(string? message = "Invalid email!") : base(message)
    {
    }
}
