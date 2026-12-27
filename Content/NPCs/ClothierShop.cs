using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using hiddencontent.Content.Items.Removed;

namespace hiddencontent.Content.NPCs
{
    public class ClothierShop : GlobalNPC
    {
        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType != NPCID.Clothier)
                return;

            var isMale = new Condition("Mods.hiddencontent.Conditions.MalePlayer", () => Main.LocalPlayer.Male);
            var isFemale = new Condition("Mods.hiddencontent.Conditions.FemalePlayer", () => !Main.LocalPlayer.Male);
            var isOktoberfest = new Condition("Mods.hiddencontent.Conditions.Oktoberfest", () =>
            {
                DateTime now = DateTime.Now;
                return (now.Month == 9 && now.Day >= 24) || now.Month == 10;
            });

            // George's Set (Blood Moon, Male)
            shop.Add<GeorgesHat>(Condition.BloodMoon, isMale);
            shop.Add<GeorgesTuxedoShirt>(Condition.BloodMoon, isMale);
            shop.Add<GeorgesTuxedoPants>(Condition.BloodMoon, isMale);

            // Fabulous Set (Blood Moon, Female)
            shop.Add<FabulousRibbon>(Condition.BloodMoon, isFemale);
            shop.Add<FabulousDress>(Condition.BloodMoon, isFemale);
            shop.Add<FabulousSlippers>(Condition.BloodMoon, isFemale);

            // Oktoberfest Sets (24 Sep - 31 Oct)
            shop.Add<AlpineHat>(isOktoberfest);
            shop.Add<Lederweste>(isOktoberfest);
            shop.Add<Lederhosen>(isOktoberfest);
            shop.Add<OktoberLocks>(isOktoberfest);
            shop.Add<DirndlBlouse>(isOktoberfest);
            shop.Add<DirndlSkirt>(isOktoberfest);
        }
    }
}