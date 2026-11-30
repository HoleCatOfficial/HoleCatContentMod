using BreadLibrary.Core.Graphics.Particles;
using DestroyerTest.Content.BorderBiome;
using DestroyerTest.Content.Particles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DestroyerTest.Content.Buffs
{
    public class DeepChill : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.pvpBuff[Type] = false;
            Main.buffNoSave[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<BorderHeatPlayer>().DeepChill = true;
            if (Main.rand.NextBool(6))
            {
                Snowflake flake = new();
                flake.Initialize(Main.rand.NextVector2FromRectangle(player.Hitbox), Main.rand.NextVector2Circular(0.5f, 0.5f), Color.SkyBlue, 0.5f);
                ParticleEngine.Particles.Add(flake);
            }
        }
    }
}