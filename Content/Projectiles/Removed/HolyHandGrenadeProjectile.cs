using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Projectiles.Removed
{
    public class HolyHandGrenadeProjectile : ModProjectile
    {
        private const int ExplosionRadiusTiles = 15;

        private static readonly SoundStyle HallelujahSound = new("hiddencontent/Content/Sounds/Hallelujah")
        {
            Volume = 0.9f
        };

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.aiStyle = ProjAIStyleID.GroundProjectile;
        }

        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.X * 0.08f;

            // Лёгкий дым, как от дымовухи, но поменьше
            if (!Main.dedServ && Projectile.timeLeft > 2)
            {
                if (Main.rand.NextBool(3))
                {
                    Dust d = Dust.NewDustDirect(
                        Projectile.position,
                        Projectile.width,
                        Projectile.height,
                        DustID.Smoke,
                        Main.rand.NextFloat(-0.6f, 0.6f),
                        Main.rand.NextFloat(-1.2f, -0.3f),
                        140,
                        default,
                        Main.rand.NextFloat(0.75f, 1.1f)
                    );
                    d.noGravity = true;
                    d.velocity *= 0.6f;
                }

                if (Main.rand.NextBool(10))
                {
                    int smokeGore = Gore.NewGore(
                        Projectile.GetSource_FromThis(),
                        Projectile.Center - new Vector2(10f, 10f),
                        new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(-0.9f, -0.2f)),
                        Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1),
                        Main.rand.NextFloat(0.45f, 0.65f)
                    );
                    Main.gore[smokeGore].alpha = 110;
                }
            }

            // В последний тик расширяем хитбокс, чтобы нанести AoE-урон всем врагам в радиусе взрыва
            if (Projectile.timeLeft <= 2)
            {
                Projectile.tileCollide = false;
                Projectile.alpha = 255;
                Projectile.Resize(ExplosionRadiusTiles * 32, ExplosionRadiusTiles * 32);
                Projectile.knockBack = 10f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                SoundEngine.PlaySound(HallelujahSound, Projectile.Center);

                for (int i = 0; i < 45; i++)
                {
                    Vector2 vel = Main.rand.NextVector2CircularEdge(10f, 10f) * Main.rand.NextFloat(0.4f, 1.3f);
                    Dust d = Dust.NewDustPerfect(Projectile.Center, i % 2 == 0 ? DustID.GoldFlame : DustID.Smoke, vel, 0, default, 1.8f);
                    d.noGravity = true;
                }
            }

            // Разрушение блоков ТОЛЬКО на сервере или в одиночной игре
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int minTileX = Utils.Clamp((int)(Projectile.Center.X / 16f - ExplosionRadiusTiles), 0, Main.maxTilesX - 1);
            int maxTileX = Utils.Clamp((int)(Projectile.Center.X / 16f + ExplosionRadiusTiles), 0, Main.maxTilesX - 1);
            int minTileY = Utils.Clamp((int)(Projectile.Center.Y / 16f - ExplosionRadiusTiles), 0, Main.maxTilesY - 1);
            int maxTileY = Utils.Clamp((int)(Projectile.Center.Y / 16f + ExplosionRadiusTiles), 0, Main.maxTilesY - 1);

            for (int x = minTileX; x <= maxTileX; x++)
            {
                for (int y = minTileY; y <= maxTileY; y++)
                {
                    float diffX = x - Projectile.Center.X / 16f;
                    float diffY = y - Projectile.Center.Y / 16f;
                    if (diffX * diffX + diffY * diffY >= ExplosionRadiusTiles * ExplosionRadiusTiles)
                        continue;

                    Tile tile = Main.tile[x, y];
                    if (tile == null || !tile.HasTile)
                        continue;

                    if (!Projectile.CanExplodeTile(x, y))
                        continue;

                    WorldGen.KillTile(x, y, false, false, false);
                    if (!tile.HasTile && Main.netMode == NetmodeID.Server)
                    {
                        NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, x, y);
                    }
                }
            }
        }
    }
}