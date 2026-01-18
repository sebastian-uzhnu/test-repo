namespace FarmStore.Modules.Main.Menu;

public static class GuestMenu
{
    public static void RenderMenu(List<MenuItem> sharedMenuItems = null)
    {
        var menuBuilder = new MenuBuilder();
        menuBuilder.AddItem("Login", MenuActionsFactory.AuthActions().Login);
        menuBuilder.AddItem("Product list", MenuActionsFactory.ProductActions().ProductList);
        menuBuilder.RenderMenu();
    }
}