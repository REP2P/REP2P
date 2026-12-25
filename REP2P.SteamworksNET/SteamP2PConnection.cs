using Steamworks;
using System;
using System.Runtime.InteropServices;

namespace REP2P.SteamworksNET
{
    public class SteamP2PConnection : P2PConnection
    {
        public override bool IsMasterClient => SteamMatchmaking.GetLobbyOwner(steamClient.Lobby) == steamId;
        public readonly SteamP2PClient steamClient;

        public CSteamID steamId { get; protected set; }

        public override string Address => steamId.m_SteamID.ToString();

        internal SteamP2PConnection(CSteamID id, SteamP2PClient client) {
            steamClient = client;
            steamId = id; 
            P2PLogger.Log($"Created Connection for {steamId.m_SteamID}");
        }
        protected override void HandleSend(byte[] data, P2PSendMode sendMode)
        {
            SteamNetworkingIdentity id = new SteamNetworkingIdentity();
            id.SetSteamID(steamId);
            GCHandle pinnedArray = GCHandle.Alloc(data, GCHandleType.Pinned);
            IntPtr pData = pinnedArray.AddrOfPinnedObject();
            int sendFlags = 0;
            switch (sendMode)
            {
                case P2PSendMode.Unreliable:
                    sendFlags = Constants.k_nSteamNetworkingSend_Unreliable;
                    break;
                case P2PSendMode.Reliable:
                    sendFlags = Constants.k_nSteamNetworkingSend_Reliable;
                    break;
            }
            var result = SteamNetworkingMessages.SendMessageToUser(ref id, pData, (uint)data.Length, sendFlags | Constants.k_nSteamNetworkingSend_AutoRestartBrokenSession, steamClient.Channel);
            if (result != EResult.k_EResultOK)
            {
                P2PLogger.LogError($"Error sending message to user {steamId}: {result}");
            }
            pinnedArray.Free();
        }


        public override string GetData(string key)
        {
            return SteamMatchmaking.GetLobbyMemberData(steamClient.Lobby, steamId, key);
        }
    }
}
