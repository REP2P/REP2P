using System;
using System.Collections.Generic;
using System.Text;

namespace REP2P
{


    /// <summary>Contains event data for when a packet is received.</summary>
    public class P2PReceivedEventArgs : EventArgs
    {
        /// <summary>The connection from which the packet was received.</summary>
        public readonly P2PConnection FromConnection;
        /// <summary>The ID of the packet.</summary>
        public readonly int PacketId;
        /// <summary>The received packet.</summary>
        public readonly P2PPacket Packet;

        /// <summary>Initializes event data.</summary>
        /// <param name="fromConnection">The connection from which the packet was received.</param>
        /// <param name="packetId">The ID of the packet.</param>
        /// <param name="packet">The received packet.</param>
        public P2PReceivedEventArgs(P2PConnection fromConnection, int packetId, P2PPacket packet)
        {
            FromConnection = fromConnection;
            PacketId = packetId;
            Packet = packet;
        }
    }

    /// <summary>
    /// Contains event data when you disconnect
    /// </summary>
    public class P2PDisconnectedEventArgs : EventArgs
    {
        /// <summary>
        /// Disconnect reason
        /// </summary>
        public DisconnectReason DisconnectReason;

        /// <summary>
        /// Creates event data
        /// </summary>
        /// <param name="disconnectReason">reason for disconnecting</param>
        public P2PDisconnectedEventArgs(DisconnectReason disconnectReason)
        {
            DisconnectReason = disconnectReason;
        }
    }
    /// <summary>
    /// Contains event data when you disconnect
    /// </summary>
    public class P2PClientConnectedEventArgs : EventArgs
    {
        /// <summary>
        /// Connection of address connecting
        /// </summary>
        public P2PConnection Connection;

        /// <summary>
        /// Creates event data
        /// </summary>
        /// <param name="connection">Connection of address connecting</param>
        public P2PClientConnectedEventArgs(P2PConnection connection)
        {
            Connection = connection;
        }
    }
    /// <summary>
    /// Contains event data when you disconnect
    /// </summary>
    public class P2PClientDisconnectedEventArgs : EventArgs
    {
        /// <summary>
        /// Address of client disconnecting
        /// </summary>
        public string Address;

        /// <summary>
        /// Creates event data
        /// </summary>
        /// <param name="address">Address of client disconnecting</param>
        public P2PClientDisconnectedEventArgs(string address)
        {
            Address = address;
        }
    }
}
