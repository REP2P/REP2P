using System;
using System.Collections.Generic;
using System.Linq;

namespace REP2P
{    /// <summary>The reason the connection attempt was rejected.</summary>
    public enum RejectReason : byte
    {
        /// <summary>No response was received from the server (because the client has no internet connection, the server is offline, no server is listening on the target endpoint, etc.).</summary>
        NoConnection,
        /// <summary>The client is already connected.</summary>
        AlreadyConnected,
        /// <summary>The server is full.</summary>
        ServerFull,
        /// <summary>The connection attempt was rejected.</summary>
        Rejected,
        /// <summary>The connection attempt was rejected and custom data may have been included with the rejection packet.</summary>
        Custom
    }

    /// <summary>The reason for a disconnection.</summary>
    public enum DisconnectReason : byte
    {
        /// <summary>No connection was ever established.</summary>
        NeverConnected,
        /// <summary>The connection attempt was rejected by the server.</summary>
        ConnectionRejected,
        /// <summary>The active transport detected a problem with the connection.</summary>
        TransportError,
        /// <summary>The connection timed out.</summary>
        /// <remarks>
        ///   This also acts as the fallback reason—if a client disconnects and the packet containing the <i>real</i> reason is lost
        ///   in transmission, it can't be resent as the connection will have already been closed. As a result, the other end will time
        ///   out the connection after a short period of time and this will be used as the reason.
        /// </remarks>
        TimedOut,
        /// <summary>The client was forcibly disconnected by the server.</summary>
        Kicked,
        /// <summary>The server shut down.</summary>
        ServerStopped,
        /// <summary>The disconnection was initiated by the client.</summary>
        Disconnected,
        /// <summary>The connection's loss and/or resend rates exceeded the maximum acceptable thresholds, or a reliably sent packet could not be delivered.</summary>
        PoorConnection
    }
    /// <summary>
    /// A client that can connect to a room and send/receive data from other peers in a p2p mesh
    /// </summary>
    public class P2PClient
    {
        private IP2PClient transport;
        private P2PConnection masterClient;
        private P2PConnection connection;
        private Dictionary<string, P2PConnection> clients;
        private string logName;

        /// <summary>Invoked when a connection to the server is established.</summary>
        public event EventHandler Connected;

        /// <summary>Invoked when disconnected from the server.</summary>
        public event EventHandler<P2PDisconnectedEventArgs> Disconnected;
        /// <summary>Invoked when a client connects.</summary>
        public event EventHandler<P2PClientConnectedEventArgs> ClientConnected;
        /// <summary>Invoked when a packet is received.</summary>
        public event EventHandler<P2PReceivedEventArgs> PacketReceived;
        /// <summary>Invoked when a client disconnects.</summary>
        public event EventHandler<P2PClientDisconnectedEventArgs> ClientDisconnected;

        /// <summary>Encapsulates a method that handles a packet from a client.</summary>
        /// <param name="fromAddress">The address of the client from whom the packet was received.</param>
        /// <param name="packet">The packet that was received.</param>
        public delegate void PacketHandler(string fromAddress, P2PPacket packet);
        /// <summary>The number of currently connected clients.</summary>
        public int ClientCount => clients.Count;
        /// <summary>
        /// Currently connected clients
        /// </summary>
        public P2PConnection[] Clients => clients.Values.ToArray();

        /// <summary>
        /// Master client of server
        /// </summary>
        public P2PConnection MasterClient => masterClient;
        /// <summary>Whether or not the client is currently connected.</summary>
        public bool IsConnected => !(connection is null) && connection.IsConnected;

        /// <summary>
        /// Handles intial setup
        /// </summary>
        /// <param name="transport">selected transport</param>
        /// <param name="logName">The name to use when logging packets via P2PLogger</param>
        public P2PClient(IP2PClient transport, string logName)
        {
            this.transport = transport;
            this.logName = logName;
        }

        /// <summary>
        /// Changes the transport
        /// </summary>
        /// <param name="newTransport">new p2p client transport</param>
        public void ChangeTransport(IP2PClient newTransport)
        {
            Disconnect();
            transport = newTransport;
        }

        /// <summary>
        /// Disconnects from current server
        /// </summary>
        public void Disconnect()
        {
            P2PLogger.Log($"[{logName}] Attempting to disconnect...");
            if (connection == null || !IsConnected)
                return;
            UnsubFromTransportEvents();
            transport.Disconnect();
        }

        /// <summary>
        /// Sends packets to selected target
        /// </summary>
        /// <param name="target">connection receiving the packet</param>
        /// <param name="packet">packet</param>
        /// <param name="sendMode">is reliable?</param>
        public void Send(P2PConnection target, P2PPacket packet, P2PSendMode sendMode = default)
        {
            target.Send(packet, sendMode);
        }

        /// <summary>
        /// Sends packets to selected target
        /// </summary>
        /// <param name="address">address of the connection receiving the packet</param>
        /// <param name="packet">packet</param>        
        /// /// <param name="sendMode">is reliable?</param>
        public void Send(string address, P2PPacket packet, P2PSendMode sendMode = default)
        {
            clients[address].Send(packet, sendMode);
        }

        /// <summary>
        /// Creates a session
        /// </summary>
        /// <param name="maxConnections">max connections in session</param>
        /// <param name="session">session type</param>
        public bool CreateSession(int maxConnections = 100, P2PSession session = P2PSession.Public)
        {
            return Connect("localhost", maxConnections, session, true);
        }

        /// <summary>
        /// Connects to that session address
        /// </summary>
        /// <param name="address">remote session address</param>
        /// <param name="maxConnections">how many connections can go into that session</param>
        /// <param name="session">session type</param>
        /// <param name="createSession">will it create a session</param>
        public bool Connect(string address, int maxConnections = 100, P2PSession session = P2PSession.Public, bool createSession = false)
        {
            Disconnect();

            SubToTransportEvents();

            P2PLogger.Log($"[{logName}] Connecting to {address}...");
            bool connected = transport.Connect(address, out connection, out string error);

            if (connected)
            {
                P2PLogger.Log($"[{logName}] Successfully connected to {address}.");
            }
            else
            {
                P2PLogger.Log($"[{logName}] Failed to connect to {address}: {error}");
                UnsubFromTransportEvents();
            }

            return connected;
        }
        /// <summary>
        /// Handles any events
        /// </summary>
        public void Update()
        {
            transport.Poll();
        }


        /// <summary>Subscribes appropriate methods to the transport's events.</summary>
        private void SubToTransportEvents()
        {
            transport.Connected += TransportConnected;
            transport.ClientConnected += Transport_ClientConnected;
            transport.ClientDisconnected += Transport_ClientDisconnected;
            transport.DataReceived += HandleData;
            transport.Disconnected += TransportDisconnected;
        }

        private void Transport_ClientDisconnected(object sender, P2PClientDisconnectedEventArgs e)
        {
            clients.Remove(e.Address);
        }

        private void Transport_ClientConnected(object sender, P2PClientConnectedEventArgs e)
        {
            clients.Add(e.Connection.Address, e.Connection);
        }

        /// <summary>Unsubscribes methods from all of the transport's events.</summary>
        private void UnsubFromTransportEvents()
        {
            transport.Connected -= TransportConnected;
            transport.ClientConnected -= Transport_ClientConnected;
            transport.ClientDisconnected -= Transport_ClientDisconnected;
            transport.DataReceived -= HandleData;
            transport.Disconnected -= TransportDisconnected;
        }

        private void TransportDisconnected(object sender, P2PDisconnectedEventArgs e)
        {
            Disconnect();
            Disconnected?.Invoke(sender, e);
        }

        private void HandleData(object sender, P2PReceivedEventArgs e)
        {
            PacketReceived?.Invoke(sender, e);
        }

        private void TransportConnected(object sender, EventArgs e)
        {
            Connected?.Invoke(sender, e);
        }
    }
}
