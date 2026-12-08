namespace REP2P
{
    /// <summary>
    /// Class to represent local/remote connection
    /// </summary>
    public abstract class P2PConnection
    {
        /// <summary>
        /// Represents if its connected to your current room
        /// </summary>
        public bool IsConnected => isConnected;
        /// <summary>
        /// Represents if its connected to your current room
        /// </summary>
        protected abstract bool isConnected { get; }

        /// <summary>
        /// Sends a packet to this connection
        /// </summary>
        /// <param name="packet"></param>
        public void Send(P2PPacket packet)
        {
            HandleSend(packet.ToArray());
        }

        /// <summary>
        /// Handle packet that is going to be sent to this connection
        /// </summary>
        /// <param name="packet"></param>
        protected abstract void HandleSend(byte[] packet);
    }
}
