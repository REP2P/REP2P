namespace REP2P
{
    /// <summary>
    /// Class to represent local/remote connection
    /// </summary>
    public abstract class P2PConnection
    {
        /// <summary>
        /// Is Master Client of the server?
        /// </summary>
        public bool IsMasterClient => isMasterClient;
        /// <summary>
        /// Is Master Client of the server?
        /// </summary>
        protected abstract bool isMasterClient { get; }

        /// <summary>
        /// Address of the connection
        /// </summary>
        public string Address => address;
        /// <summary>
        /// Address of the connection
        /// </summary>
        protected abstract string address { get; }
        /// <summary>
        /// Represents if its connected to your current room
        /// </summary>
        public bool IsConnected => isConnected;
        /// <summary>
        /// Represents if its connected to your current room
        /// </summary>
        protected abstract bool isConnected { get; }

        internal P2PClient Client { get; set; }

        internal void Initialize(P2PClient client)
        {
            Client = client;
        }

        /// <summary>
        /// Sends a packet to this connection
        /// </summary>
        /// <param name="packet">packet</param>        
        /// /// <param name="sendMode">is reliable?</param>
        public void Send(P2PPacket packet, P2PSendMode sendMode = default)
        {
            HandleSend(packet.ToArray(), sendMode);
        }

        /// <summary>
        /// Handle packet that is going to be sent to this connection
        /// </summary>
        /// <param name="data">data from packet in bytes</param>        
        /// /// <param name="sendMode">is reliable?</param>
        protected abstract void HandleSend(byte[] data, P2PSendMode sendMode);

        /// <summary>
        /// returns data of this connection
        /// </summary>
        /// <param name="key">key of data</param>
        public abstract string GetData(string key);
    }
}
