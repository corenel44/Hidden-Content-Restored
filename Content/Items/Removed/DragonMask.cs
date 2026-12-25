using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using hiddencontent.Content.Items.Removed;

namespace hiddencontent.Content.Items.Removed
{
    [AutoloadEquip(EquipType.Head)]
    public class DragonMask : ModItem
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
            Item.value = Item.sellPrice(gold: 15); // 45 золота за сет
            Item.rare = ItemRarityID.Pink;
            Item.defense = 26;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.15f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.15f;
            player.GetCritChance(DamageClass.Melee) += 5f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<DragonBreastplate>() &&
                   legs.type == ModContent.ItemType<DragonGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = SetBonusText.Value;
            player.GetAttackSpeed(DamageClass.Melee) += 0.21f;
            player.moveSpeed += 0.21f;
        }

        // Эффект шлейфа (afterimage), работает и в ванити-слотах, и в мультиплеере
        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadow = true;
        }

        public override void AddRecipes()
        {
            // Вариант с Адамантитовым шлемом
            CreateRecipe()
                .AddIngredient(ItemID.HallowedMask)
                .AddIngredient(ItemID.CobaltHelmet)
                .AddIngredient(ItemID.MythrilHelmet)
                .AddIngredient(ItemID.AdamantiteHelmet)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil) // работает и на Мифриловой, и на Орихалковой наковальне
                .Register();

            // Вариант с Титановым шлемом
            CreateRecipe()
                .AddIngredient(ItemID.HallowedMask)
                .AddIngredient(ItemID.CobaltHelmet)
                .AddIngredient(ItemID.MythrilHelmet)
                .AddIngredient(ItemID.TitaniumHelmet)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}