using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Head)]
    public class GeorgesHat : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 18;
            Item.value = Item.buyPrice(gold: 1);
            Item.rare = ItemRarityID.White;
            Item.vanity = true;
        }
    }
}