using System;

namespace REP2P
{
    /// <summary>
    /// P2P Logging handler
    /// </summary>
    public static class P2PLogger
    {
        private const string logName = "P2PLogger";
        /// <summary>Encapsulates a method used to log messages.</summary>
        /// <param name="log">The message to log.</param>
        public delegate void LogMethod(string log);
        /// <summary>Encapsulates a method used to log exceptions.</summary>
        /// <param name="exception">The exception to log.</param>
        /// <remarks>This takes nothing but the exception so that methods which log exceptions natively (such as Unity's
        /// <c>Debug.LogException</c>) can be used directly. Any accompanying message is logged separately, just before it.</remarks>
        public delegate void ExceptionLogMethod(Exception exception);

        private static LogMethod infoLog;
        private static LogMethod warnLog;
        private static LogMethod errorLog;
        private static ExceptionLogMethod exceptionLog;

        /// <summary>
        /// Initializes the P2PLogger with your logging method of choice
        /// </summary>
        /// <param name="infoLogger"></param>
        /// <param name="warnLogger"></param>
        /// <param name="errorLogger"></param>
        /// <param name="exceptionLogger"></param>
        public static void Initialize(LogMethod infoLogger, LogMethod warnLogger, LogMethod errorLogger, ExceptionLogMethod exceptionLogger)
        {
            infoLog = infoLogger;
            warnLog = warnLogger;
            errorLog = errorLogger;
            exceptionLog = exceptionLogger;
        }

        /// <summary>
        /// Log info to the console
        /// </summary>
        /// <param name="log">info</param>
        public static void Log(object log)
        {
            infoLog?.Invoke($"[{logName}] INFO: " + log);
        }


        /// <summary>
        /// Log warning to the console
        /// </summary>
        /// <param name="log">warning</param>
        public static void LogWarning(object log)
        {
            warnLog?.Invoke($"[{logName}] WARNING: " + log);
        }

        /// <summary>
        /// Log error to the console
        /// </summary>
        /// <param name="log">error</param>
        public static void LogError(object log)
        {
            errorLog?.Invoke($"[{logName}] ERROR: " + log);
        }

        /// <summary>
        /// Log error to the console
        /// </summary>
        /// <param name="exception">exception</param>
        public static void LogException(Exception exception)
        {
            exceptionLog?.Invoke(exception);
        }
    }
}
