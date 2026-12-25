using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Projectiles.Removed
{
    public class EtherianJavelinProjectile : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.DD2JavelinHostile}";

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.ai[0]++;

            // Первые 35 тиков (~0.6 сек) летит ровно по прицелу без падения,
            // затем начинает плавно снижаться по нормальной дуге копья
            if (Projectile.ai[0] > 35f)
            {
                Projectile.velocity.X *= 0.99f;
                Projectile.velocity.Y += 0.14f;
                if (Projectile.velocity.Y > 16f)
                    Projectile.velocity.Y = 16f;
            }

            // Остриё смотрит строго по вектору скорости
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4 * 3f;
        }

        public override void OnKill(int timeLeft)
        {
            // Звук удара о блок/врага и пара искр при разрушении
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            for (int i = 0; i < 6; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone, 0f, 0f, 100, default, 0.9f);
            }
        }
    }
}