using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Projectiles.Removed;

namespace hiddencontent.Content.Items.Removed
{
    public class VulcanBolt : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 12;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 14;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.knockBack = 8.5f;
            Item.value = Item.sellPrice(copper: 30);
            Item.rare = ItemRarityID.Orange;
            Item.shoot = ModContent.ProjectileType<VulcanBoltProjectile>();
            Item.shootSpeed = 12f;
            Item.ammo = AmmoID.Arrow;
        }
    }
}