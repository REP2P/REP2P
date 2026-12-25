using System;
using System.Collections.Generic;
using System.Text;

namespace REP2P
{
    /// <summary>Contains event Data for when a message is received.</summary>
    public class P2PMessageReceivedEventArgs : EventArgs
    {
        /// <summary>The Connection from which the message was received.</summary>
        public readonly P2PConnection FromConnection;
        /// <summary>The ID of the message.</summary>
        public readonly int MessageId;
        /// <summary>The received message.</summary>
        public readonly P2PMessage Message;

        /// <summary>Initializes event Data.</summary>
        /// <param name="fromConnection">The Connection from which the message was received.</param>
        /// <param name="messageId">The ID of the message.</param>
        /// <param name="message">The received message.</param>
        public P2PMessageReceivedEventArgs(P2PConnection fromConnection, int messageId, P2PMessage message)
        {
            FromConnection = fromConnection;
            MessageId = messageId;
            Message = message;
        }
    }


    /// <summary>Contains event Data for when a message is received.</summary>
    public class P2PDataReceivedEventArgs : EventArgs
    {
        /// <summary>The Connection from which the message was received.</summary>
        public readonly P2PConnection FromConnection;
        /// <summary>The number of bytes that were received.</summary>
        public readonly int Amount;
        /// <summary>An array containing the received data.</summary>
        public readonly byte[] Data;

        /// <summary>Initializes event Data.</summary>
        /// <param name="fromConnection">The Connection from which the message was received.</param>
        /// <param name="amount">The number of bytes that were received.</param>
        /// <param name="data">An array containing the received data.</param>
        public P2PDataReceivedEventArgs(P2PConnection fromConnection, int amount, byte[] data)
        {
            FromConnection = fromConnection;
            Amount = amount;
            Data = data;
        }
    }

    /// <summary>
    /// Contains event Data when you disconnect
    /// </summary>
    public class P2PDisconnectedEventArgs : EventArgs
    {
        /// <summary>
        /// Disconnect reason
        /// </summary>
        public DisconnectReason DisconnectReason;

        /// <summary>
        /// Creates event Data
        /// </summary>
        /// <param name="disconnectReason">reason for disconnecting</param>
        public P2PDisconnectedEventArgs(DisconnectReason disconnectReason)
        {
            DisconnectReason = disconnectReason;
        }
    }
    /// <summary>
    /// Contains event Data when you disconnect
    /// </summary>
    public class P2PClientConnectedEventArgs : EventArgs
    {
        /// <summary>
        /// Connection of address connecting
        /// </summary>
        public P2PConnection Connection;

        /// <summary>
        /// Creates event Data
        /// </summary>
        /// <param name="connection">Connection of address connecting</param>
        public P2PClientConnectedEventArgs(P2PConnection connection)
        {
            Connection = connection;
        }
    }
    /// <summary>
    /// Contains event Data when you disconnect
    /// </summary>
    public class P2PClientDisconnectedEventArgs : EventArgs
    {
        /// <summary>
        /// Client disconnecting
        /// </summary>
        public P2PConnection Connection;

        /// <summary>
        /// Creates event Data
        /// </summary>
        /// <param name="connection">connection of client disconnecting</param>
        public P2PClientDisconnectedEventArgs(P2PConnection connection)
        {
            Connection = connection;
        }
    }
}
