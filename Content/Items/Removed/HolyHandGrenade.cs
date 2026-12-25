using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Projectiles.Removed;

namespace hiddencontent.Content.Items.Removed
{
    public class HolyHandGrenade : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 600;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 26;
            Item.height = 28;
            Item.useTime = 44;
            Item.useAnimation = 44;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.consumable = true;
            Item.maxStack = 5;
            Item.knockBack = 10f;
            Item.value = Item.buyPrice(silver: 50);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = false;
            Item.shoot = ModContent.ProjectileType<HolyHandGrenadeProjectile>();
            Item.shootSpeed = 6.5f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Dynamite, 5)
                .AddIngredient(ItemID.BottledWater, 5)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}