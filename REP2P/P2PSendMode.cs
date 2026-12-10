using System;
using System.Collections.Generic;
using System.Text;

namespace REP2P
{
    /// <summary>
    /// P2P Send Mode Reliablity
    /// </summary>
    public enum P2PSendMode
    {
        /// <summary>
        /// Packets will be received by the endpoint
        /// </summary>
        Reliable,
        /// <summary>
        /// Packets may not be received by the endpoint
        /// </summary>
        Unreliable
    }
}
