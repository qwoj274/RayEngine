using Raylib_cs;
using System;
using RayEngine.Logging;

namespace RayEngine.Core
{
    internal struct GameSettings
    {
        public int WindowWidth;
        public int WindowHeight;
        public bool ExclusiveFullscreen;
        public bool VsyncEnabled;
        public bool Msaa4xEnabled;
        public int TargetFPS;

        public static ConfigFlags GetFlag(string settingName)
        {
            const ConfigFlags FlagNotFound = 0;
            
            switch (settingName)
            {
                case nameof(VsyncEnabled):
                    return ConfigFlags.VSyncHint;
                case nameof(Msaa4xEnabled):
                    return ConfigFlags.Msaa4xHint;
                default:
                    Logger.Log($"Missing flag \"{settingName}\", using 0 by default", LogType.LOG_WARN);
                    return FlagNotFound;
            }
        }
    }
}
