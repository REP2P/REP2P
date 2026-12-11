using System;

namespace REP2P
{
    /// <summary>
    /// P2P Client Transport
    /// </summary>
    public interface IP2PClient
    {
        /// <summary>Invoked when a local Connection is established at the transport level.</summary>
        event EventHandler Connected;
        /// <summary>Invoked when a remote Connection is established at the transport level.</summary>
        event EventHandler<P2PClientConnectedEventArgs> ClientConnected;
        /// <summary>Invoked when a remote Connection is disconnected at the transport level.</summary>
        event EventHandler<P2PClientDisconnectedEventArgs> ClientDisconnected;
        /// <summary>Invoked when Data is received by the transport.</summary>
        event EventHandler<P2PDataReceivedEventArgs> DataReceived;
        /// <summary>Invoked when a disconnection is initiated or detected by the transport.</summary>
        event EventHandler<P2PDisconnectedEventArgs> Disconnected;

        /// <summary>
        /// Disconnects from current session
        /// </summary>
        void Disconnect();

        /// <summary>Starts the transport and attempts to connect to the given host address.</summary>
        /// <param name="address">The host address to connect to.</param>
        /// <param name="connection">The pending Connection. <see langword="null"/> if an issue occurred.</param>
        /// <param name="connectError">The error message associated with the issue that occurred, if any.</param>        
        /// <param name="maxConnections">how many connections can go into that session</param>
        /// <param name="session">session type</param>
        /// <param name="createSession">will it create a session</param>
        /// <returns><see langword="true"/> if a Connection attempt will be made. <see langword="false"/> if an issue occurred (such as <paramref name="address"/> being in an invalid format) and a Connection attempt will <i>not</i> be made.</returns>
        bool Connect(string address, out P2PConnection connection, out string connectError, int maxConnections = 100, P2PSession session = P2PSession.Public, bool createSession = false);

        /// <summary>
        /// Handles any events
        /// </summary>
        void Poll();

        /// <summary>
        /// Sets your Data for other clients to see
        /// </summary>
        /// <param name="key">the key of Data</param>
        /// <param name="value">the value of the Data</param>
        void SetLocalData(string key, string value);

        /// <summary>
        /// returns your Data
        /// </summary>
        /// <param name="key">the key of Data</param>
        string GetLocalData(string key);

        /// <summary>
        /// Sets session Data for other clients to see
        /// </summary>
        /// <param name="key">the key of Data</param>
        /// <param name="value">the value of the Data</param>
        void SetSessionData(string key, string value);

        /// <summary>
        /// returns session Data
        /// </summary>
        /// <param name="key">the key of Data</param>
        string GetSessionData(string key);
    }
}
