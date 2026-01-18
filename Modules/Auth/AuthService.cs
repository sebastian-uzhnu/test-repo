using FarmStore.Modules.Config;
using FarmStore.Modules.Main;
using FarmStore.Modules.Shared;
using FarmStore.Modules.User;
using FarmStore.Modules.User.Entities;
using Spectre.Console;

namespace FarmStore.Modules.Auth;

public class AuthService
{
    private const string FilePath = "Data/Database/users.csv";

    private readonly UserService _userService = new();
    private readonly ConfigService _configService = new();

    public bool IsEmailExists(string email)
    {
        string[] lines = File.ReadAllLines(FilePath);

        foreach (var line in lines.Skip(1))
        {
            try
            {
                var user = UserCsvParser.Parse(line);
                if (user.Email == email) return true;
            }
            catch (Exception)
            {
                Console.WriteLine("Error");
            }
        }

        return false;
    }

    public void Login()
    {
        string email = ConsoleUtils.ReadUserEmail();

        while (!IsEmailExists(email))
        {
            AnsiConsole.Markup($"[underline red]{Constants.UserNotFound}\n[/]");
            email = ConsoleUtils.ReadUserEmail();
        }

        string password = ConsoleUtils.ReadUserInput("Enter your password: ");

        UserEntity? user = _userService.GetByEmail(email);

        while (user?.Password != password)
        {
            AnsiConsole.Markup($"[underline red]{Constants.InvalidLogin}\n[/]");
            Login();
        }

        var loginUser = (UserEntity)user;

        // save user session
        SaveUserSession(loginUser);

        Console.Clear();

        // login to the system
        PersonalizedMenuFactory.RenderMenu(loginUser);
    }

    public void SignUp()
    {
        string firstName = ConsoleUtils.ReadUserInput("Enter you first name: ");
        string lastName = ConsoleUtils.ReadUserInput("Enter your last name: ");

        // Можемо читати саме емайл з валідацією, використовуючи SpectreConsole
        string email = ConsoleUtils.ReadUserEmail();

        // Check if email already exists
        while (IsEmailExists(email))
        {
            AnsiConsole.Markup("[underline red]The email has been taken!\n[/]");
            email = ConsoleUtils.ReadUserEmail();
        }

        string password = ConsoleUtils.ReadUserInput("Enter your password: ");

        while (!ValidationUtils.IsValidPassword(password))
        {
            AnsiConsole.Markup($"[underline red]{Constants.TooShortPasswordMessage}\n[/]");
            password = ConsoleUtils.ReadUserInput("Enter your password: ");
        }

        string confirmPassword = ConsoleUtils.ReadUserInput("Confirm your password: ");

        while (password != confirmPassword)
        {
            AnsiConsole.Markup($"[underline red]{Constants.PasswordDoesntMatch}\n[/]");
            confirmPassword = ConsoleUtils.ReadUserInput("Confirm your password: ");
        }

        try
        {
            var user = new UserEntity(1, firstName, lastName, email, password, "user");
            UserValidator.Validate(user);

            _userService.Create(user);

            AnsiConsole.Markup($"[green]{Constants.SuccessSignUp}\n[/]");

            // save user session
            SaveUserSession(user);

            // clean the console to keep it clean
            Console.Clear();

            // login to the system
            PersonalizedMenuFactory.RenderMenu(user);
        }
        catch (Exception)
        {
            AnsiConsole.Markup($"[underline red]{Constants.UnexpectedError}\n[/]");
        }
    }

    public UserEntity? GetAuthUser()
    {
        string configKey = ConfigConstants.UserSession;

        ConfigEntity? sessionConfig = _configService.GetByKey(ConfigConstants.UserSession);
        if (sessionConfig?.Key != configKey || string.IsNullOrEmpty(sessionConfig?.Value))
            return default;

        UserEntity? user = _userService.GetByEmail(((ConfigEntity)sessionConfig).Value);
        return user;
    }

    public bool IsAuthenticated()
    {
        var user = GetAuthUser();
        return user != null && ((UserEntity)user).IsValid();
    }

    private void SaveUserSession(UserEntity user)
    {
        _configService.CreateOrUpdate(new ConfigEntity(ConfigConstants.UserSession, user.Email));
    }
}