using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Items.Removed;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Legs)]
    public class DragonGreaves : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 15);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 14;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.Melee) += 0.02f;
            player.moveSpeed += 0.14f;
        }

        public override void AddRecipes()
        {
            // Вариант с Адамантитовыми поножами
            CreateRecipe()
                .AddIngredient(ItemID.HallowedGreaves)
                .AddIngredient(ItemID.CobaltLeggings)
                .AddIngredient(ItemID.MythrilGreaves)
                .AddIngredient(ItemID.AdamantiteLeggings)
                .AddIngredient(ItemID.SoulofMight, 15)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // Вариант с Титановыми поножами
            CreateRecipe()
                .AddIngredient(ItemID.HallowedGreaves)
                .AddIngredient(ItemID.CobaltLeggings)
                .AddIngredient(ItemID.MythrilGreaves)
                .AddIngredient(ItemID.TitaniumLeggings)
                .AddIngredient(ItemID.SoulofMight, 15)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}