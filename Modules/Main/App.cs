using FarmStore.Modules.Auth;
using FarmStore.Modules.Config;
using FarmStore.Modules.Main.Menu;
using FarmStore.Modules.User;
using FarmStore.Modules.User.Entities;
using Spectre.Console;

namespace FarmStore.Modules.Main;

public class App
{
    private static readonly AuthService AuthService = new();

    public static void Start()
    {
        // TODO: initialize database with all the columns
        // initialize settings and config

        // Check if user session exists
        bool isAuth = AuthService.IsAuthenticated();

        // Render Intro
        Intro.RenderIntro();

        // Render menu
        while (true)
        {
            if (!isAuth) AuthMenu.RenderMenu();
            else
            {
                var user = AuthService.GetAuthUser();
                PersonalizedMenuFactory.RenderMenu((UserEntity)user!);
                Console.ReadKey();

            }
        }
    }
}
