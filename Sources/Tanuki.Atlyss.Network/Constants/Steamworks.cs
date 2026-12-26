using Steamworks;

namespace Tanuki.Atlyss.Network.Constants;

public static class Steamworks
{
    public const EChatMemberStateChange CHAT_MEMBER_STATE_REMOVED_MASK =
        EChatMemberStateChange.k_EChatMemberStateChangeLeft |
        EChatMemberStateChange.k_EChatMemberStateChangeDisconnected |
        EChatMemberStateChange.k_EChatMemberStateChangeKicked |
        EChatMemberStateChange.k_EChatMemberStateChangeBanned;
}
