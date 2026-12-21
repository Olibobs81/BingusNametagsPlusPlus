using BingusNametagsPlusPlus.Utilities;
using System.Collections.Generic;
using System.Linq;

namespace BingusNametagsPlusPlus.Classes
{
    public class PlayerPreferences
    {
        public string Color = "#ffffff";
        public string Version = "0.0.0";
        public bool IsBold;
        public bool IsItalic;
        public bool IsUnderlined;

        public static Dictionary<string, object> Construct()
        {
            var color = Config.Current.NetworkColor.First() == '#' ? Config.Current.NetworkColor[1..] : Config.Current.NetworkColor;

            return new Dictionary<string, object>
            {
                { "Color", color },
                { "isBold", Config.Current.NetworkBold },
                { "isItalic", Config.Current.NetworkItalic },
                { "isUnderlined", Config.Current.NetworkUnderline },
                { "version", Constants.Version}
            };
        }

        public static PlayerPreferences FromEvent(Dictionary<string, object> data)
        {
            return new PlayerPreferences()
            {
                Color = (string)data["Color"],
                Version = (string)data["version"],
                IsBold = (bool)data["isBold"],
                IsItalic = (bool)data["isItalic"],
                IsUnderlined = (bool)data["isUnderlined"]
            };
        }
    }
}
