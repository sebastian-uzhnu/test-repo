namespace FarmStore.Modules.Shared;

public static class Constants
{
    public static readonly string DefaultValue = "-";
    
    public static readonly string TooShortPasswordMessage =
        "Password should not be less that 6 characters!";

    public static readonly string PasswordDoesntMatch = "Password doesn't match!";
    public static readonly string SuccessSignUp = "Welcome to the Farm Store!";
    public static readonly string UserNotFound = "The user has not been found!";
    public static readonly string UnexpectedError = "Unexpected error occured. Please, try again...";
    public static readonly string InvalidLogin = "Email or password is not valid!";
}