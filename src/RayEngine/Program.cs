using System;
using RayEngine.Core;
using RayEngine.Core.Entity;
using RayEngine.Logging;
using RayEngine.Render.Shapes;
using Raylib_cs;

internal class Program
{
    private static void Main(string[] args)
    {
        Logger.ChangeRaylibLogLevel = false;
        Logger.SetLogLevel(LogType.Info);
        Logger.Log("Hello World!", LogType.Debug);
        Game game = new(
            name: "SnakeGame",
            settings: new GameSettings
            {
                WindowWidth = 720,
                WindowHeight = 480,
                VsyncEnabled = true,
                Msaa4xEnabled = true,
                ExclusiveFullscreen = true,
                TargetFPS = 180,
            }
        );
        IEntity entity = new TestEntity(new Circle(10, Color.Green));
        var guid = game.EntityHandler.Register(entity);
        if (guid != null)
        {
            var givenEntity = game.EntityHandler.GetEntity((Guid)guid);
            Logger.Log($"Entity with type {givenEntity.GetType()} has been created", LogType.Info);
        }

        game.Run();
    }
}