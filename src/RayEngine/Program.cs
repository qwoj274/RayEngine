using RayEngine.Core;
using RayEngine.Core.Entity;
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
                Msaa4xEnabled = true,
                ExclusiveFullscreen = true,
                TargetFPS = 180,
            }
        );

        game.EntityHandler.CreateNew(
                new TestEntity(
                        new RayEngine.Render.Shapes.Circle(10, Color.Green)
                    )
            );

        game.Run();
    }
}
