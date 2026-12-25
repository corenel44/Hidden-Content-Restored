using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    public class Tizona : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 55;
            Item.DamageType = DamageClass.Melee;
            Item.width = 48;
            Item.height = 48;
            Item.useTime = 26;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.scale = 1.15f;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3)) // частота спавна: чем меньше число, тем гуще огонь (1-3)
            {
                int dust = Dust.NewDust(
                    new Vector2(hitbox.X, hitbox.Y),
                    hitbox.Width,
                    hitbox.Height,
                    DustID.Torch, // ванильный огонь (без дебаффа)
                    player.velocity.X * 0.2f + (player.direction * 3f),
                    player.velocity.Y * 0.2f,
                    100,
                    default,
                    2f // размер частиц, как на скрине (можно 1.5f–2.2f)
                );
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0.7f;
            }
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Шанс вызвать кровотечение
            if (Main.rand.NextBool(3))
            {
                target.AddBuff(BuffID.Bleeding, 300); // 5 секунд
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Excalibur, 1)
                .AddIngredient(ItemID.AdamantiteBar, 15)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15) 
                .AddTile(TileID.MythrilAnvil)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.Excalibur, 1)
                .AddIngredient(ItemID.TitaniumBar, 15)
                .AddIngredient(ModContent.ItemType<SoulOfBlight>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}