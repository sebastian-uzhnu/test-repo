using FarmStore.Modules.Auth;
using FarmStore.Modules.Product;
using FarmStore.Modules.User;

namespace FarmStore.Modules.Main;

public static class MenuActionsFactory
{
    public static UserMenuActions UserActions()
    {
        return new UserMenuActions();
    }

    public static ProductMenuActions ProductActions()
    {
        return new ProductMenuActions();
    }

    public static AuthMenuActions AuthActions()
    {
        return new AuthMenuActions();
    }

    public static SharedMenuActions SharedActions()
    {
        return new SharedMenuActions();
    }
}