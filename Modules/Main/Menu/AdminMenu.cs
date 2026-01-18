using FarmStore.Modules.Shared;
using Spectre.Console;

namespace FarmStore.Modules.Main.Menu;

public class AdminMenu
{
    // main entry / вхідна точна
    public void RenderMenu()
    {
        Console.WriteLine("Welcome Admin!");
        Console.WriteLine("1. Список користувачів");
        Console.WriteLine("2. Список товарів");
        Console.WriteLine("3. Список категорії");

        int choice = ConsoleUtils.ReadIntUserInput();

        AnsiConsole.Write(new Rule());

        if (choice == 1) UsersList();
        if (choice == 2) ProductList();
    }

    public void EditUser()
    {
        Console.WriteLine("Якого користувача ви хочете редагувати?");
        int choice = ConsoleUtils.ReadIntUserInput("ID: ");
    }

    public void DeactivateUser()
    {
        Console.WriteLine("Якого користувача ви хочете деактивува?");
        int choice = ConsoleUtils.ReadIntUserInput("ID: ");
        Console.WriteLine($"Користувач: {choice} успішно деактивовний! ");
    }

    public void UsersList()
    {
        // Create a table
        var table = new Table();

        table.AddColumn("Id");
        table.AddColumn("Name");

        table.AddRow("1", "Ivan");
        table.AddRow("1", "Vasya");

        AnsiConsole.Write(table);
        Console.WriteLine();

        AnsiConsole.Markup("[underline red]Дії над користувачами:[/]");
        
        Console.WriteLine();
        Console.WriteLine("1. Редагувати користувача");
        Console.WriteLine("2. Видалити користувача");
        Console.WriteLine("3. Деактивувати користувача");
        
        int choice = ConsoleUtils.ReadIntUserInput();
        
        if (choice == 1) EditUser();
        if (choice == 2)
        {
            ConsoleUtils.NotImplemented();
        }
        if (choice == 3) DeactivateUser();
    }


    public void ProductList()
    {
        // Create a table
        var table = new Table();

        table.AddColumn("Id");
        table.AddColumn("Name");

        table.AddRow("1", "Молоко");
        table.AddRow("2", "Сир");

        AnsiConsole.Write(table);
        Console.WriteLine();
        Console.WriteLine("Дії над продуктами:");
        Console.WriteLine("1. Редагувати продукт");
        Console.WriteLine("2. Видалити продукт");
        Console.WriteLine("3. Додати продукт");

        int choice = ConsoleUtils.ReadIntUserInput();

        if (choice == 1) EditUser();
        if (choice == 2)
        {
            ConsoleUtils.NotImplemented();
        }

        if (choice == 3) DeactivateUser();
    }
}