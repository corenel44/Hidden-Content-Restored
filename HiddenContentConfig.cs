using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace hiddencontent
{
    [BackgroundColor(22, 28, 52, 235)]
    public class HiddenContentConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        [Header("UI")]

        [DefaultValue(true)]
        [BackgroundColor(40, 52, 92, 225)]
        public bool ShowModMenu;
    }
}