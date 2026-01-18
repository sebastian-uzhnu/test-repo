namespace FarmStore.Modules.Auth;

public class AuthMenuActions
{
    private readonly AuthService _authService = new();

    public void Login()
    {
        _authService.Login();
    }
    
    public void SignUp()
    {
        _authService.SignUp();
    }
}