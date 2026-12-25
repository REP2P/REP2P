using Steamworks;

namespace REP2P.Facepunch.Steamworks
{
    public class SteamP2PConnection : P2PConnection
    {
        public readonly Friend friend;
        public readonly SteamP2PClient steamClient;
        public override bool IsMasterClient => steamClient.Lobby.IsOwnedBy(friend.Id);

        public override string Address => friend.Id.Value.ToString();


        internal SteamP2PConnection(Friend friend, SteamP2PClient steamClient)
        {
            this.friend = friend;
            this.steamClient = steamClient;
            P2PLogger.Log($"Created Connection for {friend.Id.Value}");
        }

        protected override void HandleSend(byte[] data, P2PSendMode sendMode)
        {
            SteamNetworking.SendP2PPacket(friend.Id, data, nChannel: steamClient.Channel, sendType: sendMode == P2PSendMode.Reliable ? P2PSend.Reliable : P2PSend.Unreliable);
        }

        public override string GetData(string key) => steamClient.Lobby.GetMemberData(friend, key);
    }
}