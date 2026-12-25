using System.Collections.Generic;

namespace REP2P
{
    /// <summary>
    /// Start Arguments, used to configure the session
    /// </summary>
    public struct P2PStartSessionArgs
    {
        /// <summary>
        /// Is open or closed for connections
        /// </summary>
        public bool? isOpen;
        /// <summary>
        /// Is visible in matchmaking lists
        /// </summary>
        public bool? isVisble;

        /// <summary>
        /// Id of the session that will be created/joined
        /// </summary>
        public string sessionId;
        /// <summary>
        /// Max Connections of the session
        /// </summary>
        public int maxConnections;
        /// <summary>
        /// session data applied on create
        /// </summary>
        public Dictionary<string, string> sessionData;
    }
}
