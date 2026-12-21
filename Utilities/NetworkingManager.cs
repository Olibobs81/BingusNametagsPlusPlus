using BingusNametagsPlusPlus.Classes;
using BingusNametagsPlusPlus.Vendor.GL;
using System.Collections.Generic;

namespace BingusNametagsPlusPlus.Utilities;

public static class NetworkingManager
{
    public static Dictionary<NetPlayer, PlayerPreferences> BNPreferences = new();

    public static NetChannel? PreferencesChannel;

    public static void Init()
    {
        PreferencesChannel ??= new NetChannel("BNPP-preferences");
        PreferencesChannel.OnReceivedMessage += OnCommChannelMessage;

        NetworkSystem.Instance.OnJoinedRoomEvent.Add(() => SendPreferences());
        NetworkSystem.Instance.OnPlayerJoined.Add((_) => SendPreferences());

        NetworkSystem.Instance.OnPlayerLeft.Add((_) => BNPreferences.Remove(_));
        NetworkSystem.Instance.OnReturnedToSinglePlayer.Add(() => BNPreferences.Clear());
    }

	public static void SendPreferences()
	{
        if (!Config.Current.CustomNametags)
            return;

        var data = PlayerPreferences.Construct();
        PreferencesChannel?.SendMessage(data, NetworkSystem.Instance.PlayerListOthers);
	}

    private static void OnCommChannelMessage(NetChannelMessage message)
    {
        if (!message.TryGetValue(out Dictionary<string, object> data))
            return;

        if (PlayerPreferences.FromEvent(data) is not PlayerPreferences prefs)
            return;

        BNPreferences[message.Sender] = prefs;
    }
}