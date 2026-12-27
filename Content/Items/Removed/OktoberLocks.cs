using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Head)]
    public class OktoberLocks : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 22;
            Item.value = Item.buyPrice(silver: 80);
            Item.rare = ItemRarityID.LightRed;
            Item.vanity = true;
        }
    }
}