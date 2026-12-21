using ConsoleApp.src.Core;
using ConsoleApp.src.Core.Entity;
using Raylib_cs;

internal class Program
{
    static void Main(string[] args)
    {
        Game game = new(
            name: "SnakeGame",
            settings: new()
            {
                WindowWidth = 720,
                WindowHeight = 480,
                VsyncEnabled = true,
                WindowMode = WindowMode.Windowed,
                Msaa4xEnabled = true
            }
        );

        game.EntityHandler.CreateNew(
                new TestEntity(
                        new ConsoleApp.src.Render.Shapes.Circle(10, Color.Green)
                    )
            );

        game.Run();
    }
}
