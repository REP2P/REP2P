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
        /// Is Master Client of the session?
        /// </summary>
        public bool IsMasterClient => isMasterClient;
        /// <summary>
        /// Is Master Client of the session?
        /// </summary>
        protected abstract bool isMasterClient { get; }

        /// <summary>
        /// Address of the Connection
        /// </summary>
        public string Address => address;
        /// <summary>
        /// Address of the Connection
        /// </summary>
        protected virtual string address { get; set; }
        /// <summary>
        /// Represents if its connected to your current session
        /// </summary>
        public bool IsConnected => isConnected;
        /// <summary>
        /// Represents if its connected to your current session
        /// </summary>
        protected virtual bool isConnected { get; set; }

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
            if (!isConnected) return;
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
            isConnected = false;
        }
    }
}
