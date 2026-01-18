using FarmStore.Modules.Shared;
using Spectre.Console;

namespace FarmStore.Modules.Main;

public class MenuItem
{
    public string Text { get; }
    public Action Action { get; }

    public MenuItem(string text, Action action)
    {
        Text = text;
        Action = action;
    }
}

public class MenuBuilder
{
    private readonly List<MenuItem> _menuItems = new();

    public void AddItem(string text, Action action)
    {
        _menuItems.Add(new MenuItem(text, action));
    }

    public void AddBulk(List<MenuItem> menuItems)
    {
        foreach (var item in menuItems) _menuItems.Add(item);
    }

    public void RenderMenu(bool includeExit = false)
    {
        var table = new Table();
        table.AddColumn("№");
        table.AddColumn("Action");

        if (includeExit)
        {
            _menuItems.Add(new MenuItem("Exit", MenuActionsFactory.SharedActions().ExitApplication));
        }

        for (int i = 0; i < _menuItems.Count; i++)
        {
            table.AddRow((i + 1).ToString(), _menuItems[i].Text);
        }

        AnsiConsole.Write(table);
        int choice = ConsoleUtils.ReadIntUserInput("Please select an option: ");
        if (choice >= 1 && choice <= _menuItems.Count)
            _menuItems[choice - 1].Action.Invoke();
        else
            AnsiConsole.Markup("[red]Invalid choice, try again.\n[/]");
    }
}