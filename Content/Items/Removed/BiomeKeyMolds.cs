using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    public abstract class BaseKeyMold : ModItem
    {
        protected abstract int ResultKeyType { get; }

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Yellow;
            Item.value = 0;
        }

        public override void AddRecipes()
        {
            Recipe.Create(ResultKeyType)
                .AddIngredient(ItemID.TempleKey, 1)
                .AddIngredient(Type, 1)
                .AddIngredient(ItemID.SoulofFright, 5)
                .AddIngredient(ItemID.SoulofMight, 5)
                .AddIngredient(ItemID.SoulofSight, 5)
                .Register();
        }
    }

    public class JungleKeyMold : BaseKeyMold
    {
        protected override int ResultKeyType => ItemID.JungleKey;
    }

    public class CorruptionKeyMold : BaseKeyMold
    {
        protected override int ResultKeyType => ItemID.CorruptionKey;
    }

    public class CrimsonKeyMold : BaseKeyMold
    {
        protected override int ResultKeyType => ItemID.CrimsonKey;
    }

    public class HallowedKeyMold : BaseKeyMold
    {
        protected override int ResultKeyType => ItemID.HallowedKey;
    }

    public class FrozenKeyMold : BaseKeyMold
    {
        protected override int ResultKeyType => ItemID.FrozenKey;
    }

    public class KeyMoldGlobalNPC : GlobalNPC
    {
        public override void ModifyGlobalLoot(GlobalLoot globalLoot)
        {
            globalLoot.Add(ItemDropRule.ByCondition(new KeyMoldCondition(p => p.ZoneJungle), ModContent.ItemType<JungleKeyMold>(), 2500));
            globalLoot.Add(ItemDropRule.ByCondition(new KeyMoldCondition(p => p.ZoneCorrupt), ModContent.ItemType<CorruptionKeyMold>(), 2500));
            globalLoot.Add(ItemDropRule.ByCondition(new KeyMoldCondition(p => p.ZoneCrimson), ModContent.ItemType<CrimsonKeyMold>(), 2500));
            globalLoot.Add(ItemDropRule.ByCondition(new KeyMoldCondition(p => p.ZoneHallow), ModContent.ItemType<HallowedKeyMold>(), 2500));
            globalLoot.Add(ItemDropRule.ByCondition(new KeyMoldCondition(p => p.ZoneSnow), ModContent.ItemType<FrozenKeyMold>(), 2500));
        }
    }

    public class KeyMoldCondition : IItemDropRuleCondition
    {
        private readonly System.Func<Player, bool> _zoneCheck;

        public KeyMoldCondition(System.Func<Player, bool> zoneCheck)
        {
            _zoneCheck = zoneCheck;
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return Main.hardMode
                && info.player != null
                && !info.npc.SpawnedFromStatue
                && info.npc.type != NPCID.MeteorHead
                && info.npc.value > 0f
                && _zoneCheck(info.player);
        }

        public bool CanShowItemDropInUI() => false;
        public string GetConditionDescription() => null;
    }
}