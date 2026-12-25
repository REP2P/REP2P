using Steamworks;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace REP2P.SteamworksNET
{
    // The source code of https://github.com/RugbugRedfern/Mycelium-Networking-For-Content-Warning/ is used partially under the Attribution-NonCommercial-ShareAlike 4.0 International license
    public class SteamP2PClient : IP2PClient
    {
        public readonly int Channel = 0;

        public CSteamID Lobby { get; private set; }
        public event EventHandler Connected;
        public event EventHandler<P2PClientConnectedEventArgs> ClientConnected;
        public event EventHandler<P2PClientDisconnectedEventArgs> ClientDisconnected;
        public event EventHandler<P2PDataReceivedEventArgs> DataReceived;
        public event EventHandler<P2PDisconnectedEventArgs> Disconnected;
        private readonly Dictionary<CSteamID, SteamP2PConnection> connections = new Dictionary<CSteamID, SteamP2PConnection>();
        private readonly Callback<LobbyEnter_t> onLobbyEnterCallback;
        private readonly Callback<LobbyChatUpdate_t> onLobbyChatUpdateCallback;
        public SteamP2PClient(int channel = 0)
        {
            Channel = 0;
            onLobbyEnterCallback = Callback<LobbyEnter_t>.Create(OnLobbyEnter);
            onLobbyChatUpdateCallback = Callback<LobbyChatUpdate_t>.Create(OnLobbyChatUpdate);
        }

        private void OnLobbyEnter(LobbyEnter_t param)
        {
            Connected?.Invoke(this, EventArgs.Empty);
            Lobby = new CSteamID(param.m_ulSteamIDLobby);
        }

        private void OnLobbyChatUpdate(LobbyChatUpdate_t param)
        {
            switch ((EChatMemberStateChange)param.m_rgfChatMemberStateChange)
            {
                case EChatMemberStateChange.k_EChatMemberStateChangeEntered:
                    var connection = new SteamP2PConnection(new CSteamID(param.m_ulSteamIDUserChanged), this);
                    connections.Add(connection.steamId, connection);
                    ClientConnected?.Invoke(this, new P2PClientConnectedEventArgs(connection));
                    break;
                case EChatMemberStateChange.k_EChatMemberStateChangeLeft:
                case EChatMemberStateChange.k_EChatMemberStateChangeDisconnected:
                case EChatMemberStateChange.k_EChatMemberStateChangeKicked:
                case EChatMemberStateChange.k_EChatMemberStateChangeBanned:
                    connection = connections[new CSteamID(param.m_ulSteamIDUserChanged)];
                    connections.Remove(connection.steamId);
                    ClientDisconnected?.Invoke(this, new P2PClientDisconnectedEventArgs(connection));
                    if (connection.steamId == SteamUser.GetSteamID()) OnDisconnect(DisconnectReason.Disconnected);
                    break;
            }
        }
        private void OnDisconnect(DisconnectReason reason)
        {
            Disconnected?.Invoke(this, new P2PDisconnectedEventArgs(reason));
        }

        public void Disconnect()
        {
            SteamMatchmaking.LeaveLobby(Lobby);
            OnDisconnect(DisconnectReason.Disconnected);
        }

        public string GetLocalData(string key)=>SteamMatchmaking.GetLobbyMemberData(Lobby, SteamUser.GetSteamID(), key);

        public string GetSessionData(string key)=>SteamMatchmaking.GetLobbyData(Lobby, key);

        public void Poll()
        {
            ReceiveMessages();
        }
        const int MAX_MESSAGES = 500;
        static IntPtr[] outMessages = new IntPtr[MAX_MESSAGES];
        public void ReceiveMessages()
        {
            int count = SteamNetworkingMessages.ReceiveMessagesOnChannel(Channel, outMessages, MAX_MESSAGES);
            //if (P2PNetwork.debug && count > 0) P2PLogger.Log($"Inbound {count} Messages from SteamNetworkingMessages");
            for (int i = 0; i < count; i++)
            {
                IntPtr outMessage = outMessages[i];

                int messageSize = Marshal.SizeOf(outMessage);
                if (messageSize > Constants.k_cbMaxSteamNetworkingSocketsMessageSizeSend)
                {
                    P2PLogger.LogError($"Ignored message because its size was above the max ({messageSize}/{Constants.k_cbMaxSteamNetworkingSocketsMessageSizeSend})");
                    SteamNetworkingMessage_t.Release(outMessages[i]);
                    continue;
                }

                SteamNetworkingMessage_t steamNetworkingMessage = Marshal.PtrToStructure<SteamNetworkingMessage_t>(outMessage);

                CSteamID sender = steamNetworkingMessage.m_identityPeer.GetSteamID();

                // Ignore them if their steam id is null (happens sometimes idk)
                if (sender == null)
                {
                    SteamNetworkingMessage_t.Release(outMessages[i]);
                    continue;
                }

                // Ignore them if they're not in the lobby
                if (connections[sender] == null)
                {
                    SteamNetworkingMessage_t.Release(outMessages[i]);
                    continue;
                }

                byte[] managedArray = new byte[steamNetworkingMessage.m_cbSize];
                Marshal.Copy(steamNetworkingMessage.m_pData, managedArray, 0, steamNetworkingMessage.m_cbSize);
                try
                {
                    DataReceived?.Invoke(this, new P2PDataReceivedEventArgs(connections[sender], steamNetworkingMessage.m_cbSize, managedArray));
                }
                catch (Exception ex)
                {
                    P2PLogger.LogError($"Error receiving data from {sender}: {ex.Message} {ex.StackTrace}");
                }

                SteamNetworkingMessage_t.Release(outMessages[i]);
            }
        }

        public void SetLocalData(string key, string value)
        {
            SteamMatchmaking.SetLobbyMemberData(Lobby, key, value);
        }

        public void SetSessionData(string key, string value)
        {
            SteamMatchmaking.SetLobbyData(Lobby, key, value);
        }

        public bool StartGame(P2PStartSessionArgs startSessionArgs, out P2PConnection connection, out string connectError)
        {
            connection = null;
            connectError = string.Empty;
            try
            {
                connection = new SteamP2PConnection(SteamUser.GetSteamID(), this);

                if (string.IsNullOrEmpty(startSessionArgs.sessionId))
                {
                    var lobbyType = startSessionArgs.isVisble.HasValue ? (startSessionArgs.isVisble.Value ? ELobbyType.k_ELobbyTypePublic : ELobbyType.k_ELobbyTypePrivate) : ELobbyType.k_ELobbyTypePrivate;
                    SteamMatchmaking.CreateLobby(lobbyType, startSessionArgs.maxConnections);
                }
                else
                {
                    SteamMatchmaking.JoinLobby(new CSteamID(ulong.Parse(startSessionArgs.sessionId)));
                }         
                if (startSessionArgs.isOpen.HasValue)
                {
                    SteamMatchmaking.SetLobbyJoinable(Lobby, startSessionArgs.isOpen.Value);
                }
                return Lobby.IsValid();
            }
            catch (Exception e)
            {
                connection = null;
                connectError = e.Message;
                return false;
            }
        }
    }
}
