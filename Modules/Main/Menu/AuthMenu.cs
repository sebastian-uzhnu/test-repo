namespace FarmStore.Modules.Main.Menu;

public static class AuthMenu
{
    public static void RenderMenu()
    {
        var menuBuilder = new MenuBuilder();
        menuBuilder.AddItem("Login", MenuActionsFactory.AuthActions().Login);
        menuBuilder.AddItem("Sign up", MenuActionsFactory.AuthActions().SignUp);
        menuBuilder.AddItem("Login as guest", () => GuestMenu.RenderMenu());
        menuBuilder.RenderMenu(true);
    }
}