using DestroyerTest.Common.DropRules;
using DestroyerTest.Common.Systems;
using DestroyerTest.Content.Ammunitions;
using DestroyerTest.Content.Consumables;
using DestroyerTest.Content.Consumables.Flasks;
using DestroyerTest.Content.Entities;
using DestroyerTest.Content.Equips;
using DestroyerTest.Content.Equips.ScepterAccessories;
using DestroyerTest.Content.MeleeWeapons;
using DestroyerTest.Content.MeleeWeapons.AncientSword;
using DestroyerTest.Content.Resources;
using DestroyerTest.Content.Scepter;
using DestroyerTest.Content.Tiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace DestroyerTest.Common.NPC_Folder
{
    /*
    __/\\\________/\\\______/\\\_        
     _\/\\\_____/\\\//___/\\\\\\\_       
      _\/\\\__/\\\//_____\/////\\\_      
       _\/\\\\\\//\\\_________\/\\\_     
        _\/\\\//_\//\\\________\/\\\_    
         _\/\\\____\//\\\_______\/\\\_   
          _\/\\\_____\//\\\______\/\\\_  
           _\/\\\______\//\\\_____\/\\\_ 
            _\///________\///______\///_  
    https://symboldb.org/font-generator/big/
    */

    //This class is rather messy, and is one of two prime warnings to NOT godclass your stuff.
    public class DTGlobal : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        private bool KilledSpaz = false;
        private bool KilledRet = false;
        public static bool HasKilledAMechBoss = false;

        bool flag1 = false;
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            //I have no idea why this is here. Genuinely I have no idea.
            if (npc.type == ModContent.NPCType<WyvernCorpseHead>())
            {
                flag1 = false;
            }
        }

        public override void PostAI(NPC npc)
        {
            HasKilledAMechBoss = (DownedBossSystem.downedDestroyerBoss || DownedBossSystem.downedSkeletronPrimeBoss || DownedBossSystem.downedTwinsBoss);

            if (npc.type == ModContent.NPCType<WyvernCorpseHead>() && !npc.active && !flag1)
            {
                ScreenFlashSystem.FlashIntensity = 1f;
                SunlightModification.Reset();
                flag1 = true;
            }
        }

        public void UpdateDivinePlayers()
        {
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                if (DivineServantSystem.IsServant[i])
                {
                    DivineServantSystem.Level[i]++;
                }
            }
        }
        public override void OnKill(NPC npc)
        {
            if (npc.type == NPCID.KingSlime && !DownedBossSystem.downedKingSlimeBoss)
            {
                DTUtils.NPCDownTally[NPCID.KingSlime]++;

                UpdateDivinePlayers();
                DownedBossSystem.downedKingSlimeBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.EyeofCthulhu && !DownedBossSystem.downedEoCBoss)
            {
                DTUtils.NPCDownTally[NPCID.EyeofCthulhu]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedEoCBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.EaterofWorldsHead && !DownedBossSystem.downedEoWBoss)
            {
                DTUtils.NPCDownTally[NPCID.EaterofWorldsHead]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedEoWBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.BrainofCthulhu && !DownedBossSystem.downedBoCBoss)
            {
                DTUtils.NPCDownTally[NPCID.BrainofCthulhu]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedBoCBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.QueenBee && !DownedBossSystem.downedQueenBeeBoss)
            {
                DTUtils.NPCDownTally[NPCID.QueenBee]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedQueenBeeBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.Deerclops && !DownedBossSystem.downedDeerclopsMiniBoss)
            {
                DTUtils.NPCDownTally[NPCID.Deerclops]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedDeerclopsMiniBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.SkeletronHead && !DownedBossSystem.downedSkeletronBoss)
            {
                DTUtils.NPCDownTally[NPCID.SkeletronHead]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedSkeletronBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == ModContent.NPCType<ConstitutionBoss>() && !DownedBossSystem.downedConstitutionBoss)
            {
                DTUtils.NPCDownTally[ModContent.NPCType<ConstitutionBoss>()]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedConstitutionBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.WallofFlesh && !DownedBossSystem.downedWallBoss)
            {
                DTUtils.NPCDownTally[NPCID.WallofFlesh]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedWallBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.TheDestroyer && !DownedBossSystem.downedDestroyerBoss)
            {
                DTUtils.NPCDownTally[NPCID.TheDestroyer]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedDestroyerBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.Spazmatism && !DownedBossSystem.downedTwinsBoss)
            {
                DTUtils.NPCDownTally[NPCID.Spazmatism]++;
                UpdateDivinePlayers();
                KilledSpaz = true;
                if (KilledRet == true)
                {
                    DownedBossSystem.downedTwinsBoss = true;
                }
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.Retinazer && !DownedBossSystem.downedTwinsBoss)
            {
                DTUtils.NPCDownTally[NPCID.Retinazer]++;
                UpdateDivinePlayers();
                KilledRet = true;
                if (KilledSpaz == true)
                {
                    DownedBossSystem.downedTwinsBoss = true;
                }
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.BloodNautilus && !DownedBossSystem.downedNautilusMiniBoss)
            {
                DTUtils.NPCDownTally[NPCID.BloodNautilus]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedNautilusMiniBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.QueenSlimeBoss && !DownedBossSystem.downedQueenSlimeBoss)
            {
                DTUtils.NPCDownTally[NPCID.QueenSlimeBoss]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedQueenSlimeBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.Plantera && !DownedBossSystem.downedPlanteraBoss)
            {
                DTUtils.NPCDownTally[NPCID.Plantera]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedPlanteraBoss = true;
                Main.NewText("The Evil and Hallow have begun a counteroffensive!");
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == ModContent.NPCType<IchorNodeMB>() && !DownedBossSystem.downedIchorNodeMiniBoss)
            {
                DTUtils.NPCDownTally[ModContent.NPCType<IchorNodeMB>()]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedIchorNodeMiniBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == ModContent.NPCType<CursedFlameNodeMB>() && !DownedBossSystem.downedCursedFlameNodeMiniBoss)
            {
                DTUtils.NPCDownTally[ModContent.NPCType<CursedFlameNodeMB>()]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedCursedFlameNodeMiniBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == ModContent.NPCType<BlessedNodeMB>() && !DownedBossSystem.downedBlessedNodeMiniBoss)
            {
                DTUtils.NPCDownTally[ModContent.NPCType<BlessedNodeMB>()]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedBlessedNodeMiniBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.Golem && !DownedBossSystem.downedGolemBoss)
            {
                DTUtils.NPCDownTally[NPCID.Golem]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedGolemBoss = true;
                ModContent.GetInstance<HeliciteSystem>().BlessWorldWithHelicite();
                //Main.NewText("Fragments of the ancient sun embed themselves in the rock deep down...", ColorLib.TenebrisMagenta);

                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.DukeFishron && !DownedBossSystem.downedFishronBoss)
            {
                DTUtils.NPCDownTally[NPCID.DukeFishron]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedFishronBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.HallowBoss && !DownedBossSystem.downedEmpressBoss)
            {
                DTUtils.NPCDownTally[NPCID.HallowBoss]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedEmpressBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == NPCID.CultistBoss && !DownedBossSystem.downedCultistBoss)
            {
                DTUtils.NPCDownTally[NPCID.CultistBoss]++;
                UpdateDivinePlayers();
                if (!DownedBossSystem.downedCultistBoss && (DTCrossMod.RemnantsIsLoaded || !WorldGen.crimson))
                {
                    SoundStyle TenebrisSpawn = new SoundStyle("DestroyerTest/Assets/Audio/TenebrisSpawn");
                    if (Main.dedServ == false)
                    {
                        SoundEngine.PlaySound(TenebrisSpawn);
                        Main.NewText("Your world and the Shade World have connected!", ColorLib.TenebrisMagenta);
                    }

                    CorruptionModificationSystem.Generation();
                }


                DownedBossSystem.downedCultistBoss = true;
                if (!DTFlags.TenebrisCanSpawnInWorldEvilBiome)
                {
                    DTFlags.TenebrisCanSpawnInWorldEvilBiome = true;
                }
                if (!DTFlags.TenebrisCanSpawnInShimmerBiome)
                {
                    DTFlags.TenebrisCanSpawnInShimmerBiome = true;
                }
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }

            }
            if (npc.type == NPCID.MoonLordCore && !DownedBossSystem.downedLunarBoss)
            {
                DTUtils.NPCDownTally[NPCID.MoonLordCore]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedLunarBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == ModContent.NPCType<WyvernCorpseHead>() && !DownedBossSystem.downedWyvernCorpseBoss)
            {
                DTUtils.NPCDownTally[ModContent.NPCType<WyvernCorpseHead>()]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedWyvernCorpseBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == ModContent.NPCType<NightmareRoseBoss>() && !DownedBossSystem.downedNightmareRoseBoss)
            {
                DTUtils.NPCDownTally[ModContent.NPCType<NightmareRoseBoss>()]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedNightmareRoseBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (npc.type == ModContent.NPCType<TenebrousConstruct>() && !DownedBossSystem.downedTenebrousConstructBoss)
            {
                DTUtils.NPCDownTally[ModContent.NPCType<TenebrousConstruct>()]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedTenebrousConstructBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }

            if (npc.type == ModContent.NPCType<BehemothHead>() && !DownedBossSystem.downedBehemothBoss)
            {
                DTUtils.NPCDownTally[ModContent.NPCType<BehemothHead>()]++;
                UpdateDivinePlayers();
                DownedBossSystem.downedBehemothBoss = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.WorldData);
                }
            }


            foreach (Projectile projectile in Main.projectile)
            {
                if (DTUtils.OwnedByBossNPC[projectile.type] == npc.type)
                {
                    projectile.active = false;
                }
            }
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);

        }

        public override void SetupTravelShop(int[] shop, ref int nextSlot)
        {
            if ((DTCrossMod.CalamityIsLoaded ? DownedBossSystem.downedLunarBoss : DownedBossSystem.downedTenebrousConstructBoss) && Main.rand.NextBool(4))
            {
                shop[nextSlot] = ModContent.ItemType<HoleCatHead>();
                nextSlot++;
                shop[nextSlot] = ModContent.ItemType<HoleCatBody>();
                nextSlot++;
                shop[nextSlot] = ModContent.ItemType<HoleCatLegs>();
                nextSlot++;
                shop[nextSlot] = ModContent.ItemType<HoleCatTail>();
                nextSlot++;
                shop[nextSlot] = ModContent.ItemType<HoleCatHook>();
                nextSlot++;
            }

            if (Main.rand.NextBool(4))
            {
                shop[nextSlot] = ModContent.ItemType<LaserPointer>();
            }
            nextSlot++;
        }

        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType == NPCID.Merchant)
            {
                shop.Add<OilFlask>();
                shop.Add<BrineFlask>();
                shop.Add<MineralOil>();
            }

            if (shop.NpcType == NPCID.ArmsDealer && (DownedBossSystem.downedNightmareRoseBoss || DownedBossSystem.downedWyvernCorpseBoss))
            {
                shop.Add<EndlessTenebrisBullets>(Condition.DownedCultist);
                shop.Add<EndlessHeliciteRounds>(Condition.DownedGolem);
                shop.Add<EndlessRiftRounds>(Condition.DownedMechBossAny);
            }

            if (shop.NpcType == NPCID.Mechanic)
            {
                shop.Add<MechanicalEnhancements>();
            }
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (!DTVanillaChangesConfig.instance.BossLoot)
            {
                return;
            }

            if (npc.type == NPCID.WallofFlesh)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new NotExpertDropRuleCondition(), ModContent.ItemType<LostWonder>(), 5));
                npcLoot.Add(ItemDropRule.ByCondition(new NotExpertDropRuleCondition(), ModContent.ItemType<ScepterEmblem>(), 5, 1, 1));

                npcLoot.Add(ItemDropRule.ByCondition(new NotExpertDropRuleCondition(), ModContent.ItemType<ConstantineMask>(), 1, 1, 1));
                npcLoot.Add(ItemDropRule.ByCondition(new NotExpertDropRuleCondition(), ModContent.ItemType<CoatStantine>(), 1, 1, 1));
                npcLoot.Add(ItemDropRule.ByCondition(new NotExpertDropRuleCondition(), ModContent.ItemType<ConstanJeans>(), 1, 1, 1));
            }
            if (npc.type == NPCID.QueenBee)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new NotExpertDropRuleCondition(), ModContent.ItemType<ScepterOfVespae>(), 5));
            }

            if (npc.type == NPCID.MoonLordCore)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new NotExpertDropRuleCondition(), ModContent.ItemType<TheAlkahest>(), 4));
            }
        }
    }
}