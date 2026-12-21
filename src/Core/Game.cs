using Raylib_cs;
using ConsoleApp.src.Core.Entity;

namespace ConsoleApp.src.Core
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
            Initialize();
            EntityHandler = entityHandler ?? new EntityHandler();
        }

        private void Initialize()
        {
            Raylib.SetConfigFlags(GetFlags());
            Raylib.InitWindow(Settings.WindowWidth, Settings.WindowHeight, Name);
            if (Settings.WindowMode == WindowMode.Borderless)
                Raylib.ToggleBorderlessWindowed();

            IsRunning = true;
        }

        /// if struct GameSettings will grow with boolean fields,
        /// it will be good idea to change raylib flags detection logic
        /// in the GetFlags() down here.
        
        private ConfigFlags GetFlags()
        {
            ConfigFlags flags = ConfigFlags.ResizableWindow;

            if (Settings.VsyncEnabled)
                flags |= ConfigFlags.VSyncHint;

            if (Settings.Msaa4xEnabled)
                flags |= ConfigFlags.Msaa4xHint;

            if (Settings.WindowMode == WindowMode.ExclusiveFullscreen)
                flags |= ConfigFlags.FullscreenMode;
            return flags;
        }

        public void ReloadSettings()
        {
            var flags = GetFlags();
            Raylib.SetWindowState(flags);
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
