using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace hiddencontent.Content.Items.Removed
{
    public class SoulScythe : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 55;
            Item.DamageType = DamageClass.Melee;
            Item.width = 50;
            Item.height = 50;
            Item.scale = 1.4f;
            Item.useTime = 36;
            Item.useAnimation = 36;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8.75f;
            Item.value = Item.sellPrice(gold: 3);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(2))
            {
                int dustType = Main.rand.Next(5) switch
                {
                    0 or 1 => DustID.PinkFairy,   // 71 — розовые светящиеся пузырьки
                    2 or 3 => DustID.BlueFairy,   // 73 — голубые светящиеся пузырьки
                    _ => DustID.GreenFairy        // 72 — редкие бледно-зелёные
                };

                Dust dust = Dust.NewDustDirect(
                    new Vector2(hitbox.X, hitbox.Y),
                    hitbox.Width,
                    hitbox.Height,
                    dustType,
                    player.velocity.X * 0.1f,
                    player.velocity.Y * 0.1f,
                    130,                            // полупрозрачность как у пузырей
                    default,
                    Main.rand.NextFloat(0.9f, 1.2f)
                );
                dust.noGravity = true;
                dust.velocity *= 0.2f;
            }
        }
    }
}
