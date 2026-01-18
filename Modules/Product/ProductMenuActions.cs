using FarmStore.Modules.Shared;
using Spectre.Console;

namespace FarmStore.Modules.Product;

public class ProductMenuActions
{
    private readonly ProductService _productService = new();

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
    }

    public void CreateProduct()
    {
        Console.WriteLine("Product was successfully created!");
    }

    public void UpdateProduct()
    {
        Console.WriteLine("Product was successfully updated!");
    }

    public void DeleteProduct()
    {
        // We can add support to choose from list
        int id = ConsoleUtils.ReadIntUserInput("Enter product ID:");

        bool result = _productService.DeleteById(id);

        Console.WriteLine(result
            ? $"Product: {id} successfully deleted!"
            : $"Failed to delete product: {id}");
    }
}