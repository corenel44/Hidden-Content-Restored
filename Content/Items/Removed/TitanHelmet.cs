using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Head)]
    public class TitanHelmet : ModItem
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
            Item.defense = 14;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.15f;
            player.GetCritChance(DamageClass.Ranged) += 10f;
            player.GetModPlayer<TitanArmorPlayer>().ammoSaveChance += 0.05f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<TitanMail>() &&
                   legs.type == ModContent.ItemType<TitanLeggings>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = SetBonusText.Value;
            player.GetModPlayer<TitanArmorPlayer>().ammoSaveChance += 0.28f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedHelmet)
                .AddIngredient(ItemID.CobaltMask)
                .AddIngredient(ItemID.MythrilHat)
                .AddIngredient(ItemID.AdamantiteMask)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.HallowedHelmet)
                .AddIngredient(ItemID.CobaltMask)
                .AddIngredient(ItemID.MythrilHat)
                .AddIngredient(ItemID.TitaniumMask)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }

    public class TitanArmorPlayer : ModPlayer
    {
        public float ammoSaveChance;

        public override void ResetEffects()
        {
            ammoSaveChance = 0f;
        }

        public override bool CanConsumeAmmo(Item weapon, Item ammo)
        {
            if (ammoSaveChance > 0f && Main.rand.NextFloat() < ammoSaveChance)
                return false;

            return base.CanConsumeAmmo(weapon, ammo);
        }
    }
}