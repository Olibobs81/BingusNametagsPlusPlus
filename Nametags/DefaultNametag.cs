using BingusNametagsPlusPlus.Attributes;
using BingusNametagsPlusPlus.Classes;
using BingusNametagsPlusPlus.Interfaces;
using BingusNametagsPlusPlus.Utilities;
using UnityEngine;

namespace BingusNametagsPlusPlus.Nametags;

[BingusNametagsPlugin("Default", "Bingus", "The default nametag provided by BingusNametags++. Includes platform icons and a nametag.")]
public class DefaultNametag : IBaseNametag
{
    [BingusNametagsNametag("Default", 0f)]
    public static void UpdateDefaultNametag(PlayerNametag nametag)
    {
        if (Config.Current.GFriendsIntegration && nametag.Owner.playerText1.color != Color.white)
        {
            // this is just smarter way to add GFriends integration
            // shaved off a reference to GorillaFriends by just using the nametag text color
            var nametagColor = ColorUtility.ToHtmlStringRGB(nametag.Owner.playerText1.color);
            nametag.AddStyle("color", $"#{nametagColor}");
        }

        if (Config.Current.CustomNametags && NetworkingManager.BNPreferences[nametag.Owner.Creator] is PlayerPreferences prefs)
        {

            if (NametagAppearance.TryParseColor(prefs.Color, out var parsedColor))
                nametag.AddStyle("color", $"#{ColorUtility.ToHtmlStringRGB(parsedColor)}");

            if (prefs.IsBold)
                nametag.AddStyle("b");
            else
                nametag.RemoveStyle("b");

            if (prefs.IsItalic)
                nametag.AddStyle("i");
            else
                nametag.RemoveStyle("i");

            if (prefs.IsUnderlined)
                nametag.AddStyle("u");
            else
                nametag.RemoveStyle("u");
        }

        nametag.Text = CustomIconService.Prefix(nametag) + API.GetDefaultNametagText(nametag.Owner);
    }
}
