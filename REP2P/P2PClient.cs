using System.Net;

namespace REP2P
{
    /// <summary>
    /// A client that can connect to a room and send/receive data from other peers in a p2p mesh
    /// </summary>
    public class P2PClient
    {
        private IP2PClient transport;
        private P2PConnection connection;
        private string logName;

        /// <summary>Whether or not the client is currently connected.</summary>
        public bool IsConnected => !(connection is null) && connection.IsConnected;

        /// <summary>
        /// Handles intial setup
        /// </summary>
        /// <param name="transport">selected transport</param>
        /// <param name="logName">The name to use when logging messages via P2PLogger</param>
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

            transport.Disconnect();
        }

        /// <summary>
        /// Sends packets to selected target
        /// </summary>
        /// <param name="target">connection receiving the packet</param>
        /// <param name="packet">packet</param>
        public void Send(P2PConnection target, P2PPacket packet)
        {
            target.Send(packet);
        }

        /// <summary>
        /// Connects to a server with that address
        /// </summary>
        /// <param name="address"></param>
        public bool Connect(string address)
        {
            P2PLogger.Log($"[{logName}] Connecting to {address}...");
            return transport.Connect(address);
        }
        /// <summary>
        /// Handles any events
        /// </summary>
        public void Update()
        {
            transport.Poll();
        }
    }
}
