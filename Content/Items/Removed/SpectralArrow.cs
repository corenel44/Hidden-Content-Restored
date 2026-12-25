using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Projectiles.Removed;

namespace hiddencontent.Content.Items.Removed
{
    public class SpectralArrow : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 16;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 14;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(copper: 18);
            Item.rare = ItemRarityID.Orange;
            Item.shoot = ModContent.ProjectileType<SpectralArrowProjectile>();
            Item.shootSpeed = 3.5f;
            Item.ammo = AmmoID.Arrow;
        }
    }
}
