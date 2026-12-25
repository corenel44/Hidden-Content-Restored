using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Legs)]
    public class SpectralSubligar : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 15);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 15;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.10f;
            player.GetDamage(DamageClass.Magic) += 0.10f;
            player.statManaMax2 += 30;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedGreaves)
                .AddIngredient(ItemID.CobaltLeggings)
                .AddIngredient(ItemID.MythrilGreaves)
                .AddIngredient(ItemID.AdamantiteLeggings)
                .AddIngredient(ItemID.SoulofFright, 10)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.HallowedGreaves)
                .AddIngredient(ItemID.CobaltLeggings)
                .AddIngredient(ItemID.MythrilGreaves)
                .AddIngredient(ItemID.TitaniumLeggings)
                .AddIngredient(ItemID.SoulofFright, 10)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}