using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Head)]
    public class SpectralHeadgear : ModItem
    {
        public static LocalizedText SetBonusText { get; private set; }

        public override void SetStaticDefaults()
        {
            SetBonusText = this.GetLocalization("SetBonus");
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.value = Item.sellPrice(gold: 10);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 10;
        }

        public override void UpdateEquip(Player player)
        {
            player.statManaMax2 += 120;
            player.GetDamage(DamageClass.Magic) += 0.15f;
            player.GetCritChance(DamageClass.Magic) += 15f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<SpectralArmor>() &&
                   legs.type == ModContent.ItemType<SpectralSubligar>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = SetBonusText.Value;
            player.manaCost -= 0.23f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedHeadgear)
                .AddIngredient(ItemID.CobaltHat)
                .AddIngredient(ItemID.MythrilHood)
                .AddIngredient(ItemID.AdamantiteHeadgear)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.HallowedHeadgear)
                .AddIngredient(ItemID.CobaltHat)
                .AddIngredient(ItemID.MythrilHood)
                .AddIngredient(ItemID.TitaniumHeadgear)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}