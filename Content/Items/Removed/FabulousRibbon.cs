using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Head)]
    public class FabulousRibbon : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.White;
            Item.value = Item.buyPrice(gold: 1);
            Item.vanity = true;
        }
    }
}