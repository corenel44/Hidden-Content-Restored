using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Body)]
    public class GeorgesTuxedoShirt : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 20;
            Item.value = Item.buyPrice(gold: 25);
            Item.rare = ItemRarityID.White;
            Item.vanity = true;
        }
    }
}