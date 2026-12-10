using System;

namespace REP2P
{
    /// <summary>
    /// P2P Client Transport
    /// </summary>
    public interface IP2PClient
    {
        /// <summary>Invoked when a local connection is established at the transport level.</summary>
        event EventHandler Connected;
        /// <summary>Invoked when a connection attempt fails at the transport level.</summary>
        event EventHandler ConnectionFailed;
        /// <summary>Invoked when a remote connection is established at the transport level.</summary>
        event EventHandler<P2PConnection> ClientConnected;

        /// <summary>
        /// Disconnects from current server
        /// </summary>
        void Disconnect();

        /// <summary>Starts the transport and attempts to connect to the given host address.</summary>
        /// <param name="address">The host address to connect to.</param>
        /// <param name="connection">The pending connection. <see langword="null"/> if an issue occurred.</param>
        /// <param name="connectError">The error packet associated with the issue that occurred, if any.</param>
        /// <returns><see langword="true"/> if a connection attempt will be made. <see langword="false"/> if an issue occurred (such as <paramref name="address"/> being in an invalid format) and a connection attempt will <i>not</i> be made.</returns>
        bool Connect(string address, out P2PConnection connection, out string connectError);

        /// <summary>
        /// Handles any events
        /// </summary>
        void Poll();

        /// <summary>
        /// Sets your data for other clients to see
        /// </summary>
        /// <param name="key">the key of data</param>
        /// <param name="value">the value of the data</param>
        void SetClientData(string key, string value);

        /// <summary>
        /// returns your data
        /// </summary>
        /// <param name="key">the key of data</param>
        string GetClientData(string key);

        /// <summary>
        /// Sets Server data for other clients to see
        /// </summary>
        /// <param name="key">the key of data</param>
        /// <param name="value">the value of the data</param>
        void SetServerData(string key, string value);

        /// <summary>
        /// returns Server data
        /// </summary>
        /// <param name="key">the key of data</param>
        string GetServerData(string key);
    }
}
