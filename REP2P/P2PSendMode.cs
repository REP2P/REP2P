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
        /// Messages will be received by the endpoint
        /// </summary>
        Reliable,
        /// <summary>
        /// Messages may not be received by the endpoint
        /// </summary>
        Unreliable
    }
}
