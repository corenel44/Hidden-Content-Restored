using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Projectiles.Removed
{
    public class ZapinatorProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 2;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.scale = 2f;
        }

        public override void AI()
        {
            // Если спрайт ZapinatorProjectile.png нарисован горизонтально (как на вики) - оставь так.
            // Если вертикально (остриём вверх) - добавь + MathHelper.PiOver2
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (!Main.dedServ)
            {
                Lighting.AddLight(Projectile.Center, 0.1f, 0.85f, 0.2f);
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            // Чтобы лазер светился в темноте
            return Color.White;
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ)
                return;

            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);

            for (int i = 0; i < 6; i++)
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.GreenTorch,
                    0f,
                    0f,
                    100,
                    default,
                    1.1f
                );
                d.noGravity = true;
                d.velocity *= 0.8f;
            }
        }
    }
}