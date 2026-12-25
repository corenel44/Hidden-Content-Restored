using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Projectiles.Removed;

namespace hiddencontent.Content.Items.Removed
{
    public class HeartArrow : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 4;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 14;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(copper: 50);
            Item.rare = ItemRarityID.White;
            Item.shoot = ModContent.ProjectileType<HeartArrowProjectile>();
            Item.shootSpeed = 3f;
            Item.ammo = AmmoID.Arrow;
        }
    }
}
