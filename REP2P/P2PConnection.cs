using System;
using System.Collections.Generic;

namespace REP2P
{
    /// <summary>
    /// Class to represent local/remote Connection
    /// </summary>
    public abstract class P2PConnection
    {
        /// <summary>
        /// Is master client
        /// </summary>
        public abstract bool IsMasterClient { get; }

        /// <summary>
        /// Connection endpoint address
        /// </summary>
        public abstract string Address { get; }

        /// <summary>
        /// Is connected
        /// </summary>
        public bool IsConnected { get; internal set; }


        internal P2PClient Client { get; set; }

        internal void Initialize(P2PClient client)
        {
            Client = client;
        }

        /// <summary>
        /// Sends a message to this Connection
        /// </summary>
        /// <param name="message">message</param>        
        /// /// <param name="sendMode">is reliable?</param>
        public void Send(P2PMessage message, P2PSendMode sendMode = default)
        {
            if (!IsConnected) return;
            HandleSend(message.ToArray(), sendMode);
        }

        /// <summary>
        /// Handle message that is going to be sent to this Connection
        /// </summary>
        /// <param name="data">Data from message in bytes</param>        
        /// /// <param name="sendMode">is reliable?</param>
        protected abstract void HandleSend(byte[] data, P2PSendMode sendMode);

        /// <summary>
        /// returns Data of this Connection
        /// </summary>
        /// <param name="key">key of Data</param>
        public abstract string GetData(string key);

        internal void LocalDisconnect()
        {
            IsConnected = false;
        }
    }
}
