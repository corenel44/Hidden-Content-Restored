using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Projectiles.Removed;

namespace hiddencontent.Content.Items.Removed
{
    public class RomanCandle : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 10;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 5;
            Item.width = 30;
            Item.height = 18;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = false;
            Item.shoot = ModContent.ProjectileType<VulcanBoltProjectile>();
            Item.shootSpeed = 11f;
        }

        public override bool CanReforge() => false;

        public override bool AllowPrefix(int pre) => false;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ai0: 1f, ai1: Main.rand.Next(5));
            return false;
        }
    }
}
