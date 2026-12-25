using Steamworks;
using Steamworks.Data;
using System;
using System.Collections.Generic;

namespace REP2P.Facepunch.Steamworks
{
    public class SteamP2PClient : IP2PClient
    {
        public Lobby CurrentLobby { get; set; } = default;
        internal int Channel { get; private set; } = 0;
        public Dictionary<Friend, SteamP2PConnection> connections = new Dictionary<Friend, SteamP2PConnection>();

        public event EventHandler Connected;
        public event EventHandler<P2PClientConnectedEventArgs> ClientConnected;
        public event EventHandler<P2PClientDisconnectedEventArgs> ClientDisconnected;
        public event EventHandler<P2PDataReceivedEventArgs> DataReceived;
        public event EventHandler<P2PDisconnectedEventArgs> Disconnected;

        public SteamP2PClient(int channel = 0)
        {
            Channel = channel;
        }
        private void SubToSteamEvents()
        {
            SteamNetworkingUtils.InitRelayNetworkAccess();
            SteamNetworking.OnP2PSessionRequest += HandleP2PRequest;
            SteamNetworking.AllowP2PPacketRelay(true);

            SteamMatchmaking.OnLobbyEntered += OnLobbyEntered;
            SteamMatchmaking.OnLobbyMemberJoined += OnLobbyMemberJoined;
            SteamMatchmaking.OnLobbyMemberDisconnected += OnLobbyMemberDisconnected;
        }

        private void OnLobbyMemberDisconnected(Lobby lobby, Friend friend)
        {
            connections.Remove(friend);
            SteamNetworking.CloseP2PSessionWithUser(friend.Id);
            ClientDisconnected?.Invoke(this, new P2PClientDisconnectedEventArgs(friend.Id.Value.ToString()));
        }

        private void OnLobbyMemberJoined(Lobby lobby, Friend friend)
        {
            var connection = new SteamP2PConnection(friend);
            connections.Add(friend, connection);
            SteamNetworking.AcceptP2PSessionWithUser(friend.Id);
            ClientConnected?.Invoke(this, new P2PClientConnectedEventArgs(connection));
        }

        private void OnLobbyEntered(Lobby lobby)
        {
            Connected?.Invoke(this, null);
            CurrentLobby = lobby;
        }

        private void UnsubToSteamEvents()
        {
            SteamNetworking.AllowP2PPacketRelay(false);
            foreach (var connection in connections)
            {
                SteamNetworking.CloseP2PSessionWithUser(connection.Key.Id);
            }
        }

        public bool StartGame(P2PStartSessionArgs startSessionArgs, out P2PConnection connection, out string connectError)
        {
            connection = null;
            connectError = string.Empty;
            try
            {
                SubToSteamEvents();

                connection = new SteamP2PConnection(new Friend(SteamClient.SteamId));

                Lobby? lobby = null;
                if(string.IsNullOrEmpty(startSessionArgs.sessionId))
                {
                    lobby = SteamMatchmaking.CreateLobbyAsync(startSessionArgs.maxConnections).Result;
                }
                else
                {
                    lobby = SteamMatchmaking.JoinLobbyAsync(ulong.Parse(startSessionArgs.sessionId)).Result;
                }

                if (lobby == null || lobby.Value.Id.IsValid) { 
                    throw new Exception("Lobby is not valid");
                }
                if (startSessionArgs.isVisble.HasValue)
                {
                    if (startSessionArgs.isVisble.Value) lobby.Value.SetPublic();
                    else lobby.Value.SetPrivate();
                }
                if (startSessionArgs.isOpen.HasValue)
                {
                    lobby.Value.SetJoinable(startSessionArgs.isOpen.Value);
                }
                return lobby.HasValue && lobby.Value.Id.IsValid;
            }
            catch(Exception e)
            {
                connection = null;
                connectError = e.Message;
                return false;
            }
        }

        private void HandleP2PRequest(SteamId id)
        {
            foreach(var member in CurrentLobby.Members)
            {
                if(member.Id == id)
                {
                    SteamNetworking.AcceptP2PSessionWithUser(id);
                }
            }
        }

        public void Disconnect()
        {
            UnsubToSteamEvents();
        }

        public string GetLocalData(string key)
        {
            return CurrentLobby.GetMemberData(new Friend(SteamClient.SteamId), key);
        }

        public string GetSessionData(string key)
        {
            return CurrentLobby.GetData(key);
        }

        public void Poll()
        {
            while (SteamNetworking.IsP2PPacketAvailable(Channel))
            {
                var message = SteamNetworking.ReadP2PPacket(Channel);
                if (message.HasValue)
                {
                    HandleP2PMessageFrom(message.Value.SteamId, message.Value.Data);
                }
            }
        }

        private void HandleP2PMessageFrom(SteamId steamId, byte[] data)
        {
            var connection = connections[new Friend(steamId)];
            DataReceived(this, new P2PDataReceivedEventArgs(connection, data.Length, data));
        }

        public void SetLocalData(string key, string value)
        {
            CurrentLobby.SetMemberData(key, value);
        }

        public void SetSessionData(string key, string value)
        {
            CurrentLobby.SetData(key, value);
        }
    }
}
