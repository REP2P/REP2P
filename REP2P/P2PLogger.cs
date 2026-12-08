using System;

namespace REP2P
{
    /// <summary>
    /// P2P Logging handler
    /// </summary>
    public static class P2PLogger
    {
        private const string logName = "P2PLogger";
        private static Action<string> infoLog;
        private static Action<string> warnLog;
        private static Action<string> errorLog;

        /// <summary>
        /// Initializes the P2PLogger with your logging method of choice
        /// </summary>
        /// <param name="infoLogger"></param>
        /// <param name="warnLogger"></param>
        /// <param name="errorLogger"></param>
        public static void Initialize(Action<string> infoLogger, Action<string> warnLogger, Action<string> errorLogger)
        {
            infoLog = infoLogger;
            warnLog = warnLogger;
            errorLog = errorLogger;
        }

        /// <summary>
        /// Log info to the console
        /// </summary>
        /// <param name="message">info</param>
        public static void Log(string message)
        {
            infoLog?.Invoke($"[{logName}] INFO: " + message);
        }


        /// <summary>
        /// Log warning to the console
        /// </summary>
        /// <param name="message">warning</param>
        public static void LogWarning(string message)
        {
            warnLog?.Invoke($"[{logName}] WARNING: " + message);
        }

        /// <summary>
        /// Log error to the console
        /// </summary>
        /// <param name="message">error</param>
        public static void LogError(string message)
        {
            errorLog?.Invoke($"[{logName}] ERROR: " + message);
        }
    }
}
