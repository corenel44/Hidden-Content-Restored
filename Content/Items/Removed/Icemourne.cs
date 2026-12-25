using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    public class Icemourne : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 44;
            Item.DamageType = DamageClass.Melee;
            Item.width = 48; // Подгони под реальный размер Icemourne.png
            Item.height = 48;
            Item.useTime = 31;
            Item.useAnimation = 31;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8f;
            Item.value = 0;
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.scale = 1.75f;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(2))
            {
                int dustType = Main.rand.NextBool() ? DustID.IceTorch : DustID.FrostStaff;
                Dust dust = Dust.NewDustDirect(
                    new Vector2(hitbox.X, hitbox.Y),
                    hitbox.Width,
                    hitbox.Height,
                    dustType,
                    player.velocity.X * 0.1f,
                    player.velocity.Y * 0.1f,
                    100,
                    default,
                    1.1f
                );
                dust.noGravity = true;
                dust.velocity *= 0.25f;
            }
        }
    }
}