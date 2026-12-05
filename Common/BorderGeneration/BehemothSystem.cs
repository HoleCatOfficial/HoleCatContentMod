using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DestroyerTest.Common.Systems;
using DestroyerTest.Content.Entities;
using Terraria;
using Terraria.ModLoader;

namespace DestroyerTest.Common.BorderGeneration
{
    public class BehemothSystem : ModSystem
    {
        public static bool DefeatedBehemoth = false;

        bool shouldSpawn = false;
        bool HasSpawned = false;
        public override void PreUpdateWorld()
        {
            DefeatedBehemoth = DownedBossSystem.downedBehemothBoss;
            if (!DefeatedBehemoth)
            {
                shouldSpawn = !Main.npc.Any(n => n.active && n.type == ModContent.NPCType<BehemothHead>());

                if (shouldSpawn && !HasSpawned)
                {
                    int headIndex = NPC.NewNPC(null, (int)((Main.maxTilesX / 2) * 16), (int)(Main.UnderworldLayer * 16), ModContent.NPCType<BehemothHead>());
                    HasSpawned = true;
                }
            }
            else
            {
                shouldSpawn = false;
            }
        }
    }
}
