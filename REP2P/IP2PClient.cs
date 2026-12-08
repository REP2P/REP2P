using System;
using System.Collections.Generic;
using System.Text;

namespace REP2P
{
    /// <summary>
    /// P2P Client Transport
    /// </summary>
    public interface IP2PClient
    {
        /// <summary>
        /// Disconnects from current server
        /// </summary>
        void Disconnect();
        /// <summary>
        /// Starts a server
        /// </summary>
        void Start();
        /// <summary>
        /// Connects to a server with the address
        /// </summary>
        /// <param name="address">target address</param>
        /// <returns>returns true if connected to server</returns>
        bool Connect(string address);
        /// <summary>
        /// Handles any events
        /// </summary>
        void Poll();
    }
}
