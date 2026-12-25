using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Projectiles.Removed
{
    public class TonbogiriProjectile : ModProjectile
    {
        protected virtual float HoldoutRangeMin => 60f;
        protected virtual float HoldoutRangeMax => 165f;

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.hide = true;
            Projectile.scale = 1.35f;
        }

        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            int duration = player.itemAnimationMax;
            player.heldProj = Projectile.whoAmI;

            if (Projectile.timeLeft > duration)
                Projectile.timeLeft = duration;

            Projectile.velocity = Vector2.Normalize(Projectile.velocity);

            float halfDuration = duration * 0.5f;
            float progress = Projectile.timeLeft < halfDuration
                ? Projectile.timeLeft / halfDuration
                : (duration - Projectile.timeLeft) / halfDuration;

            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter, reverseRotation: true);
            Projectile.Center = playerCenter + Vector2.SmoothStep(
                Projectile.velocity * HoldoutRangeMin,
                Projectile.velocity * HoldoutRangeMax,
                progress
            );

            Lighting.AddLight(Projectile.Center, 0.25f, 0.6f, 0.85f);
            if (!Main.dedServ && Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.BlueTorch,
                    Projectile.velocity.X * 2f,
                    Projectile.velocity.Y * 2f,
                    128,
                    default,
                    1.1f
                );
                d.noGravity = true;
            }

            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;

            // Якорь на острие (верхний левый угол нового спрайта)
            Vector2 origin = Vector2.Zero;
            float rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(135f);

            Main.EntitySpriteDraw(
                texture,
                drawPos,
                null,
                lightColor,
                rotation,
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0
            );

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(5))
            {
                target.AddBuff(BuffID.Poisoned, 300);
            }
        }
    }
}