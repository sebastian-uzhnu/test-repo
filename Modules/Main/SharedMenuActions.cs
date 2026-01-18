using FarmStore.Modules.Config;
using Spectre.Console;

namespace FarmStore.Modules.Main;

public class SharedMenuActions
{
    private readonly ConfigService _configService = new();

    public void ExitApplication()
    {
        AnsiConsole.Markup("[red]Exiting the application...\n[/]");
        Environment.Exit(0);
    }

    public void SignOut()
    {
        _configService.DeleteByKey(ConfigConstants.UserSession);
        AnsiConsole.Markup("[red]Bye bye...\n[/]");

        Console.Clear();

        /*
         *
         * A better way to handle this would be to start new process
         * and exit the current one.
         *
         * I will attach the good code in the README.md file.
         */
        App.Start();
    }
}