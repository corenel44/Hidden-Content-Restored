using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace hiddencontent.Content.Buffs
{
    public class HeartStunned : ModBuff
    {
        public override string Texture => "hiddencontent/Content/Projectiles/Removed/HeartArrowProjectile";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            NPCID.Sets.SpecificDebuffImmunity[NPCID.DukeFishron][Type] = true;
        }
    }
}
