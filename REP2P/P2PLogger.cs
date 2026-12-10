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
        /// <param name="packet">info</param>
        public static void Log(string packet)
        {
            infoLog?.Invoke($"[{logName}] INFO: " + packet);
        }


        /// <summary>
        /// Log warning to the console
        /// </summary>
        /// <param name="packet">warning</param>
        public static void LogWarning(string packet)
        {
            warnLog?.Invoke($"[{logName}] WARNING: " + packet);
        }

        /// <summary>
        /// Log error to the console
        /// </summary>
        /// <param name="packet">error</param>
        public static void LogError(string packet)
        {
            errorLog?.Invoke($"[{logName}] ERROR: " + packet);
        }
    }
}
