using Steamworks;
using Steamworks.ServerList;

namespace REP2P.Facepunch.Steamworks
{
    public class SteamP2PConnection : P2PConnection
    {
        public Friend friend { get; protected set; }
        public SteamP2PClient SteamP2PClient { get; protected set; }
        protected override bool isMasterClient => SteamP2PClient.CurrentLobby.IsOwnedBy(friend.Id);

        protected override string address => friend.Id.Value.ToString();

        protected override bool isConnected => friend.Id.IsValid && SteamP2PClient.connections.ContainsKey(friend);

        internal SteamP2PConnection(Friend friend)
        {
            this.friend = friend;
            P2PLogger.Log($"Created Connection for {friend.Id.Value}");
        }

        protected override void HandleSend(byte[] data, P2PSendMode sendMode)
        {
            SteamNetworking.SendP2PPacket(friend.Id, data, nChannel:SteamP2PClient.Channel, sendType: sendMode == P2PSendMode.Reliable ? P2PSend.Reliable : P2PSend.Unreliable);
        }

        public override string GetData(string key) => SteamP2PClient.CurrentLobby.GetMemberData(friend, key);
    }
}