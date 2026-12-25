using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    public class Scythe : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 39;
            Item.DamageType = DamageClass.Melee;
            Item.width = 46;   // Подгони под размер Scythe.png
            Item.height = 46;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = 0;
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.scale = 1f;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(2))
            {
                int dustType = Main.rand.NextBool() ? DustID.CrimsonTorch : DustID.Blood;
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
                dust.velocity *= 0.3f;
            }
        }
    }
}