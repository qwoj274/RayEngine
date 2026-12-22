using Raylib_cs;
using RayEngine.Core.Entity;
using System.Reflection;
using System.Linq;

namespace RayEngine.Core
{
    internal class Game
    {
        public string Name { get; private set; }
        public GameSettings Settings { get; private set; }
        public bool IsRunning { get; private set; } = false;
        public EntityHandler EntityHandler { get; private set; }

        public Game(string name, GameSettings settings, EntityHandler? entityHandler = null)
        {
            Name = name;
            Settings = settings;
            EntityHandler = entityHandler ?? new EntityHandler();
            Initialize();
        }

        private void Initialize()
        {
            Raylib.SetConfigFlags(GetFlags());
            Raylib.InitWindow(Settings.WindowWidth, Settings.WindowHeight, Name);
            Raylib.SetTargetFPS(Settings.TargetFPS);

            IsRunning = true;
        }

        private ConfigFlags GetFlags()
        {
            ConfigFlags flags = 0;

            FieldInfo[] fields = typeof(GameSettings).GetFields().Where(f => f.FieldType == typeof(bool)).ToArray();

            foreach (var field in fields)
            {
                string field_name = field.Name;
                if (field.GetValue(Settings) is true)
                    flags |= GameSettings.GetFlag(field_name);
            }

            return flags;
        }

        public void ReloadSettings()
        {
            var flags = GetFlags();
            Raylib.SetWindowState(flags);
        }

        public void ToggleFullscreen()
        {
            if (Settings.ExclusiveFullscreen)
                Raylib.ToggleFullscreen();
            else
                Raylib.ToggleBorderlessWindowed();
        }

        private void Render()
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Gray);
            EntityHandler.RenderAll();
            // some logic with drawing entities
            Raylib.EndDrawing();
        }

        private void Update()
        {
            // some logic with updating entities
            EntityHandler.UpdateAll();
            if (Raylib.IsKeyPressed(KeyboardKey.F11))
                ToggleFullscreen();
        }

        public void Run()
        {
            while (IsRunning)
            {
                Update();
                Render();
                IsRunning = !Raylib.WindowShouldClose();
            }

            Raylib.CloseWindow();
        }
    }
}
