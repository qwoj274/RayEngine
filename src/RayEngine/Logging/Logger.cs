using System;
using Raylib_cs;

namespace RayEngine.Logging
{
    public enum LogType
    {
        None = 0,
        Info,
        Warning,
        Error,
        Debug,
    }

    public static class Logger
    {
        /// <summary>
        /// Determines if Logger should change raylib loglevel whenever it's loglevel changes
        /// </summary>
        public static bool ChangeRaylibLogLevel { get; set; } = true;
        private static LogType CurrentLogLevel { get; set; } = LogType.Info;

        public static void SetLogLevel(LogType logType)
        {
            CurrentLogLevel = logType;
            if (ChangeRaylibLogLevel)
                Raylib.SetTraceLogLevel(GetTraceLogLevel(logType));
        }
        
        public static void Log(string msg, string from, LogType logType)
        {
            Console.Write(LogInternal(msg, from, logType));
        }

        public static void Log(string msg, LogType logType)
        {
            Console.Write(LogInternal(msg, null, logType));
        }

        private static string LogInternal(string msg, string? from, LogType logType)
        {
            if (logType > CurrentLogLevel)
                return string.Empty;
            
            var logTypeStr = GetStringLogType(logType);
            
            if (from != null)
                return $"[RayEngine] {logTypeStr}: {from}: {msg}\n";
            return $"[RayEngine] {logTypeStr}: {msg}\n";
        }

        private static string GetStringLogType(LogType logType)
        {
            return logType switch
            {
                LogType.Error => "ERR",
                LogType.Warning => "WARN",
                LogType.Debug => "DBG",
                LogType.Info => "INFO",
                _ => throw new ArgumentOutOfRangeException(nameof(logType), logType, null)
            };
        }

        private static TraceLogLevel GetTraceLogLevel(LogType logType)
        {
            return logType switch
            {
                LogType.None => TraceLogLevel.None,
                LogType.Error => TraceLogLevel.Error,
                LogType.Warning => TraceLogLevel.Warning,
                LogType.Debug => TraceLogLevel.Debug,
                _ => TraceLogLevel.All
            };
        }
    }
}
