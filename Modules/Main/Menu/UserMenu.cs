using FarmStore.Modules.User.Entities;
using Spectre.Console;

namespace FarmStore.Modules.Main.Menu;

public static class UserMenu
{
    public static void RenderMenu(UserEntity user, List<MenuItem> sharedMenuItems = null)
    {
        AnsiConsole.Markup($"[blue]Welcome back[/]" + $"[green bold] {user.FirstName} :call_me_hand:!![/]\n");

        var menuBuilder = new MenuBuilder();
        menuBuilder.AddItem("Order list", () => MenuActionsFactory.UserActions().OrderList());
        menuBuilder.AddItem("Products list", MenuActionsFactory.ProductActions().ProductList);
        menuBuilder.AddItem("My basket", () => MenuActionsFactory.UserActions().Basket());

        menuBuilder.AddBulk(sharedMenuItems);
        menuBuilder.RenderMenu(true);
    }
    
    
}