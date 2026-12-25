using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Items.Removed;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Body)]
    public class DragonBreastplate : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 20;
            Item.value = Item.sellPrice(gold: 15);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 20;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.05f;
            player.GetCritChance(DamageClass.Melee) += 10f;
        }

        public override void AddRecipes()
        {
            // Вариант с Адамантитовым нагрудником
            CreateRecipe()
                .AddIngredient(ItemID.HallowedPlateMail)
                .AddIngredient(ItemID.CobaltBreastplate)
                .AddIngredient(ItemID.MythrilChainmail)
                .AddIngredient(ItemID.AdamantiteBreastplate)
                .AddIngredient(ItemID.SoulofMight, 15)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // Вариант с Титановым нагрудником
            CreateRecipe()
                .AddIngredient(ItemID.HallowedPlateMail)
                .AddIngredient(ItemID.CobaltBreastplate)
                .AddIngredient(ItemID.MythrilChainmail)
                .AddIngredient(ItemID.TitaniumBreastplate)
                .AddIngredient(ItemID.SoulofMight, 15)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}