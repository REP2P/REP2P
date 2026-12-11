using System;
using System.Collections.Generic;
using System.Text;

namespace REP2P
{
    /// <summary>Stores information about a message that needs to be handled.</summary>
    internal readonly struct P2PMessageToHandle
    {
        /// <summary>The message that needs to be handled.</summary>
        internal readonly P2PMessage Message;
        /// <summary>The connection on which the message was received.</summary>
        internal readonly P2PConnection FromConnection;

        /// <summary>Handles initialization.</summary>
        /// <param name="message">The message that needs to be handled.</param>
        /// <param name="fromConnection">The connection on which the message was received.</param>
        public P2PMessageToHandle(P2PMessage message, P2PConnection fromConnection)
        {
            Message = message;
            FromConnection = fromConnection;
        }
    }
}
