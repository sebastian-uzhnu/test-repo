using FarmStore.Modules.User.Entities;
using Spectre.Console;

namespace FarmStore.Modules.Main.Menu;

public static class FarmerMenu
{
    public static void RenderMenu(UserEntity user, List<MenuItem> sharedMenuItems = null)
    {
        AnsiConsole.Markup("[blue]Welcome here Farmer!\n[/]");

        var menuBuilder = new MenuBuilder();
        menuBuilder.AddItem("Product list", MenuActionsFactory.ProductActions().ProductList);
        menuBuilder.AddItem("Add product", MenuActionsFactory.ProductActions().CreateProduct);
        menuBuilder.AddItem("Update product", () => MenuActionsFactory.ProductActions().UpdateProduct());
        menuBuilder.AddItem("Delete product", () => MenuActionsFactory.ProductActions().DeleteProduct());
        
        menuBuilder.AddBulk(sharedMenuItems);
        menuBuilder.RenderMenu();
    }
}