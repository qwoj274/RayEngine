using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using System.Text;

namespace RayEngine.Logging
{
    public enum LogType
    {
        LOG_INFO,
        LOG_ERR,
        LOG_WARN,
        LOG_DEBUG,
    }

    public static class Logger
    {
        public static void Log(string msg, LogType logType)
        {
            var logTypeStr = logType.ToString().Substring("LOG_".Length);
            Console.WriteLine($"{logTypeStr}: {msg}");
        }
    }
}
