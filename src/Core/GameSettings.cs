namespace ConsoleApp.src.Core
{
    internal struct GameSettings
    {
        public short WindowWidth;
        public short WindowHeight;
        public WindowMode WindowMode;
        public bool VsyncEnabled;
        public bool Msaa4xEnabled;
    }

    public enum WindowMode
    {
        Borderless,
        Windowed,
        ExclusiveFullscreen,
    }

}
