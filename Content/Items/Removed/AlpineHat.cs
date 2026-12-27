using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Head)]
    public class AlpineHat : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 18;
            Item.value = Item.buyPrice(silver: 80);
            Item.rare = ItemRarityID.LightRed;
            Item.vanity = true;
        }
    }
}