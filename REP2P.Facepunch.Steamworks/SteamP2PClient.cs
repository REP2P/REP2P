using Steamworks;
using Steamworks.Data;
using System;
using System.Collections.Generic;

namespace REP2P.Facepunch.Steamworks
{
    public class SteamP2PClient : IP2PClient
    {
        public Lobby Lobby { get; set; }
        public readonly int Channel = 0;
        public readonly Dictionary<Friend, SteamP2PConnection> connections = new Dictionary<Friend, SteamP2PConnection>();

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
            SteamMatchmaking.OnLobbyMemberLeave += OnLobbyMemberLeft;
            SteamMatchmaking.OnLobbyMemberDisconnected += OnLobbyMemberLeft;
            SteamMatchmaking.OnLobbyMemberBanned += OnLobbyMemberLeft;
            SteamMatchmaking.OnLobbyMemberKicked += OnLobbyMemberLeft;
        }

        private void OnLobbyMemberLeft(Lobby lobby, Friend friend, Friend bouncer)
        {
            P2PLogger.Log($"friend:{friend} was removed from lobby: {lobby} by bouncer:{bouncer}");
            OnLobbyMemberLeft(lobby, friend);
        }

        private void OnLobbyMemberLeft(Lobby lobby, Friend friend)
        {
            var connection = connections[friend];
            connections.Remove(friend);
            SteamNetworking.CloseP2PSessionWithUser(friend.Id);
            ClientDisconnected?.Invoke(this, new P2PClientDisconnectedEventArgs(connection));
            if (friend.Id == SteamClient.SteamId) OnDisconnect(DisconnectReason.Disconnected);
        }

        private void OnLobbyMemberJoined(Lobby lobby, Friend friend)
        {
            var connection = new SteamP2PConnection(friend, this);
            connections.Add(friend, connection);
            SteamNetworking.AcceptP2PSessionWithUser(friend.Id);
            ClientConnected?.Invoke(this, new P2PClientConnectedEventArgs(connection));
        }

        private void OnLobbyEntered(Lobby lobby)
        {
            Connected?.Invoke(this, EventArgs.Empty);
            Lobby = lobby;
        }

        private void UnsubToSteamEvents()
        {
            SteamNetworking.AllowP2PPacketRelay(false);
            foreach (var connection in connections)
            {
                SteamNetworking.CloseP2PSessionWithUser(connection.Key.Id);
            }

            SteamMatchmaking.OnLobbyEntered -= OnLobbyEntered;
            SteamMatchmaking.OnLobbyMemberJoined -= OnLobbyMemberJoined;
            SteamMatchmaking.OnLobbyMemberLeave -= OnLobbyMemberLeft;
            SteamMatchmaking.OnLobbyMemberDisconnected -= OnLobbyMemberLeft;
            SteamMatchmaking.OnLobbyMemberBanned -= OnLobbyMemberLeft;
            SteamMatchmaking.OnLobbyMemberKicked -= OnLobbyMemberLeft;
        }

        public bool StartGame(P2PStartSessionArgs startSessionArgs, out P2PConnection connection, out string connectError)
        {
            connection = null;
            connectError = string.Empty;
            try
            {
                SubToSteamEvents();

                connection = new SteamP2PConnection(new Friend(SteamClient.SteamId), this);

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
                Lobby = lobby.Value;
                return lobby.HasValue && lobby.Value.Id.IsValid;
            }
            catch(Exception e)
            {
                UnsubToSteamEvents();
                connection = null;
                connectError = e.Message;
                return false;
            }
        }

        private void HandleP2PRequest(SteamId id)
        {
            foreach(var member in Lobby.Members)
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
            Lobby.Leave();
            OnDisconnect(DisconnectReason.Disconnected);
        }

        private void OnDisconnect(DisconnectReason reason)
        {
            Disconnected?.Invoke(this, new P2PDisconnectedEventArgs(reason));
        }

        public string GetLocalData(string key)
        {
            return Lobby.GetMemberData(new Friend(SteamClient.SteamId), key);
        }

        public string GetSessionData(string key)
        {
            return Lobby.GetData(key);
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
            Lobby.SetMemberData(key, value);
        }

        public void SetSessionData(string key, string value)
        {
            Lobby.SetData(key, value);
        }
    }
}
