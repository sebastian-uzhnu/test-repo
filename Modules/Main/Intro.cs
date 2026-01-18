using Spectre.Console;

namespace FarmStore.Modules.Main;

public static class Intro
{
    public static void RenderIntro()
    {
        AnsiConsole.Write(
            new FigletText("Farm Store")
                .LeftJustified()
                .Color(Color.Green));
    }
}