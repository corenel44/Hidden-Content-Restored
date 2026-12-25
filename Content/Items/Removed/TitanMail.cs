using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Body)]
    public class TitanMail : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 20;
            Item.value = Item.sellPrice(gold: 20);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 18;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.05f;
            player.GetCritChance(DamageClass.Ranged) += 10f;
            player.GetModPlayer<TitanArmorPlayer>().ammoSaveChance += 0.05f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedPlateMail)
                .AddIngredient(ItemID.CobaltBreastplate)
                .AddIngredient(ItemID.MythrilChainmail)
                .AddIngredient(ItemID.AdamantiteBreastplate)
                .AddIngredient(ItemID.SoulofSight, 20)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.HallowedPlateMail)
                .AddIngredient(ItemID.CobaltBreastplate)
                .AddIngredient(ItemID.MythrilChainmail)
                .AddIngredient(ItemID.TitaniumBreastplate)
                .AddIngredient(ItemID.SoulofSight, 20)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}