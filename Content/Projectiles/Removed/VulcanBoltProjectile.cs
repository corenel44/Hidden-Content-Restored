using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Projectiles.Removed
{
    public class VulcanBoltProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.aiStyle = -1;
            Projectile.arrow = true;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            if (!Main.dedServ)
            {
                Lighting.AddLight(Projectile.Center, 0.9f, 0.45f, 0.15f);

                if (Main.rand.NextBool(2))
                {
                    int dustType = Projectile.ai[0] == 2 ? DustID.RainbowTorch : DustID.Torch;
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustType, 0f, 0f, 100, default, 1.1f);
                    d.noGravity = true;
                    d.velocity *= 0.25f;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == 1f)
            {
                Projectile.ai[0] = 3f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.position);

                int burstCount = Projectile.ai[0] == 2f ? 18 : 14;
                Color[] fireworkColors = { Color.Red, Color.Cyan, Color.Yellow, Color.Magenta, Color.Lime };
                Color chosenColor = fireworkColors[(int)(Projectile.ai[1] % fireworkColors.Length)];

                for (int i = 0; i < burstCount; i++)
                {
                    Vector2 vel = Main.rand.NextVector2CircularEdge(4.5f, 4.5f) * Main.rand.NextFloat(0.5f, 1.3f);
                    int dustType = Projectile.ai[0] >= 1f ? DustID.Firework_Red : DustID.Torch;
                    Dust d = Dust.NewDustPerfect(Projectile.Center, dustType, vel, 0, chosenColor, 1.25f);
                    d.noGravity = true;
                }
            }

            if (Projectile.ai[0] == 1f && Projectile.owner == Main.myPlayer)
            {
                Vector2 spawnPos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * 10f;

                for (int i = 0; i < 3; i++)
                {
                    float baseAngle = (-Projectile.velocity).ToRotation();
                    float spread = MathHelper.ToRadians(Main.rand.NextFloat(-50f, 50f));
                    Vector2 splitVel = (baseAngle + spread).ToRotationVector2() * Main.rand.NextFloat(5f, 7.5f);

                    Projectile.NewProjectile(
                        Projectile.GetSource_Death(),
                        spawnPos,
                        splitVel,
                        Type,
                        Projectile.damage,
                        Projectile.knockBack,
                        Projectile.owner,
                        ai0: 2f,
                        ai1: i + 1f
                    );
                }
            }
        }
    }
}
