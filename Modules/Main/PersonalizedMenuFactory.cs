using FarmStore.Modules.Main.Menu;
using FarmStore.Modules.User.Entities;

namespace FarmStore.Modules.Main;

public static class PersonalizedMenuFactory
{
    public static void RenderMenu(UserEntity user)
    {
        string role = user.Role;

        var sharedMenuItems = new List<MenuItem>();
        sharedMenuItems.Add(new MenuItem("Sign out", MenuActionsFactory.SharedActions().SignOut));

        switch (role)
        {
            case "user":
                UserMenu.RenderMenu(user, sharedMenuItems);
                break;
            case "admin":
                // change to use static
                new AdminMenu().RenderMenu();
                break;
            case "farmer":
                FarmerMenu.RenderMenu(user, sharedMenuItems);
                break;
            default:
                GuestMenu.RenderMenu(sharedMenuItems);
                break;
        }
    }
}