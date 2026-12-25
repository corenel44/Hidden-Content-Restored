using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Items.Removed
{
    public class GeorgesSetShop : GlobalNPC
    {
        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType == NPCID.Clothier)
            {
                var isMale = new Condition("Mods.hiddencontent.Conditions.MalePlayer", () => Main.LocalPlayer.Male);

                shop.Add<GeorgesHat>(Condition.BloodMoon, isMale);
                shop.Add<GeorgesTuxedoShirt>(Condition.BloodMoon, isMale);
                shop.Add<GeorgesTuxedoPants>(Condition.BloodMoon, isMale);
            }
        }
    }
    public class FabulousSetShop : GlobalNPC
    {
        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType == NPCID.Clothier)
            {
                Condition femalePlayer = new Condition(
                    "Mods.HiddenContentRestored.Conditions.FemalePlayer",
                    () => !Main.LocalPlayer.Male
                );

                shop.Add<FabulousRibbon>(Condition.BloodMoon, femalePlayer);
                shop.Add<FabulousDress>(Condition.BloodMoon, femalePlayer);
                shop.Add<FabulousSlippers>(Condition.BloodMoon, femalePlayer);
            }
        }
    }
}