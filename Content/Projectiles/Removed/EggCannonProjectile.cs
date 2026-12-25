using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Projectiles.Removed
{
    public class EggCannonProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.aiStyle = ProjAIStyleID.ThrownProjectile;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 600;
            AIType = ProjectileID.RottenEgg;
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item10, Projectile.position);

                string[] shards = { "EggCannonGore" };
                foreach (string shard in shards)
                {
                    Gore.NewGore(
                        Projectile.GetSource_Death(),
                        Projectile.position,
                        new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), Main.rand.NextFloat(-3f, 0.5f)),
                        Mod.Find<ModGore>(shard).Type,
                        1f
                    );
                }
            }

            if (Main.netMode != NetmodeID.MultiplayerClient && Main.rand.NextBool(4))
            {
                int npcType = Main.rand.NextBool(2)
                    ? (Main.bloodMoon ? NPCID.CorruptBunny : NPCID.Bunny)
                    : NPCID.Bird;

                int idx = NPC.NewNPC(
                    Projectile.GetSource_Death(),
                    (int)Projectile.Center.X,
                    (int)Projectile.Center.Y,
                    npcType
                );

                if (Main.netMode == NetmodeID.Server && idx < Main.maxNPCs)
                {
                    NetMessage.SendData(MessageID.SyncNPC, number: idx);
                }
            }
        }
    }
}
