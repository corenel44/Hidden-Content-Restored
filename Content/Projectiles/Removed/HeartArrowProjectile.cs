using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Buffs;

namespace hiddencontent.Content.Projectiles.Removed
{
    public class HeartArrowProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 1200;
            Projectile.arrow = true;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.WoodenArrowFriendly;
        }

        public override void AI()
        {
            // Гравитацию уже считает aiStyle = Arrow; здесь только разворот спрайта на 180°
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            if (!Main.dedServ)
            {
                Lighting.AddLight(Projectile.Center, 0.7f, 0.15f, 0.35f);

                if (Main.rand.NextBool(3))
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkFairy, 0f, 0f, 100, default, 0.9f);
                    d.noGravity = true;
                    d.velocity *= 0.25f;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Единственный враг с иммунитетом к Stunned — Duke Fishron
            if (target.type == NPCID.DukeFishron)
                return;

            // Синхронизируется автоматически между сервером и всеми клиентами (1.5 сек = 90 тиков)
            target.AddBuff(ModContent.BuffType<HeartStunned>(), 90);
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ)
                return;

            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            for (int i = 0; i < 6; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PinkFairy, 0f, 0f, 100, default, 0.9f);
            }
        }
    }

    public class HeartStunGlobalNPC : GlobalNPC
    {
        public override bool PreAI(NPC npc)
        {
            if (npc.HasBuff(ModContent.BuffType<HeartStunned>()))
            {
                npc.velocity = Vector2.Zero;
                return false;
            }
            return true;
        }
    }
}
