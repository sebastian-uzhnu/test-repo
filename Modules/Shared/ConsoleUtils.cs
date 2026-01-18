using Spectre.Console;

namespace FarmStore.Modules.Shared;

public static class ConsoleUtils
{
    public static int ReadIntUserInput(string inputText = "Your choice:")
    {
        return AnsiConsole.Prompt(new TextPrompt<int>(inputText));
    }

    public static string ReadUserInput(string inputText = "Your choice:")
    {
        return AnsiConsole.Prompt(new TextPrompt<string>(inputText));
    }

    public static void NotImplemented()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("Не імплементовано!");
        Console.ResetColor();
    }

    // Hr = Horizontal Rule
    public static void RenderHr()
    {
        AnsiConsole.Write(new Rule());
    }

    public static string ReadUserEmail(string inputText = "Enter your email:")
    {
        return AnsiConsole.Prompt(
            new TextPrompt<string>(inputText)
                .Validate((value) =>
                    ValidationUtils.IsValidEmail(value)
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Invalid email![/]")));
    }
}