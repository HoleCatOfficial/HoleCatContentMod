using DestroyerTest.Content.BorderBiome;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DestroyerTest.Content.Buffs
{
    public class HeatExhaustion : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.pvpBuff[Type] = false;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetAttackSpeed(DamageClass.Generic) -= MathHelper.Lerp(0.25f, 1.3f, player.GetModPlayer<BorderHeatPlayer>().Normalized);
            player.moveSpeed -= MathHelper.Lerp(0.3f, 1f, player.GetModPlayer<BorderHeatPlayer>().Normalized);

        }
    }
}