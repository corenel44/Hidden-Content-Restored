using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Projectiles.Removed;

namespace hiddencontent.Content.Items.Removed
{
    public class Tonbogiri : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.Spears[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 53;
            Item.DamageType = DamageClass.Melee;
            Item.width = 48;
            Item.height = 48;
            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 13f;
            Item.value = Item.sellPrice(gold: 40);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<TonbogiriProjectile>();
            Item.shootSpeed = 5.6f;
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Gungnir, 1)
                .AddIngredient(ItemID.AdamantiteBar, 15)
                .AddIngredient(ItemID.SoulofMight, 15) // Замени на ModContent.ItemType<SoulOfBlight>() если добавишь её
                .AddTile(TileID.MythrilAnvil)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.Gungnir, 1)
                .AddIngredient(ItemID.TitaniumBar, 15)
                .AddIngredient(ItemID.SoulofMight, 15) // Замени на ModContent.ItemType<SoulOfBlight>() если добавишь её
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}