using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Body)]
    public class SpectralArmor : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 20;
            Item.value = Item.sellPrice(gold: 20);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 15;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.05f;
            player.manaCost -= 0.10f;
            player.GetCritChance(DamageClass.Magic) += 10f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedPlateMail)
                .AddIngredient(ItemID.CobaltBreastplate)
                .AddIngredient(ItemID.MythrilChainmail)
                .AddIngredient(ItemID.AdamantiteBreastplate)
                .AddIngredient(ItemID.SoulofFright, 10)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.HallowedPlateMail)
                .AddIngredient(ItemID.CobaltBreastplate)
                .AddIngredient(ItemID.MythrilChainmail)
                .AddIngredient(ItemID.TitaniumBreastplate)
                .AddIngredient(ItemID.SoulofFright, 10)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}