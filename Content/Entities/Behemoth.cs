using System.IO;
using DestroyerTest.Common;
using DestroyerTest.Common.BorderGeneration;
using DestroyerTest.Common.NPC_Folder;
using DestroyerTest.Common.Systems;
using DestroyerTest.Content.Buffs;
using DestroyerTest.Content.Projectiles;
using DestroyerTest.Content.Projectiles.EntitiesProjectiles;
using DestroyerTest.Content.Resources;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace DestroyerTest.Content.Entities
{
    // These three class showcase usage of the WormHead, WormBody and WormTail classes from Worm.cs
    internal class BehemothHead : WormHead
    {
        public override int BodyType => ModContent.NPCType<BehemothBody>();

        public override int TailType => ModContent.NPCType<BehemothTail>();

        

        public override void SetStaticDefaults()
        {
            var drawModifier = new NPCID.Sets.NPCBestiaryDrawModifiers()
            { // Influences how the NPC looks in the Bestiary
              
                Position = new Vector2(40f, 24f),
                PortraitPositionXOverride = 0f,
                PortraitPositionYOverride = 12f
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, drawModifier);
        }

        public override void SetDefaults()
        {
            // Head is 10 defense, body 20, tail 30.
            NPC.CloneDefaults(NPCID.DiggerHead);
            NPC.width = NPC.height = 100;
            NPC.life = NPC.lifeMax = 600000;

            NPC.HitSound = DTAssetLib.Charge.WoodyTick with { Pitch = -1f };
            NPC.defense = 1000;
            NPC.noGravity = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            ShouldPlayDigSound = false;
            
        }


        public override bool CheckActive()
        {
            return false;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            // We can use AddRange instead of calling Add multiple times in order to add multiple items at once
            bestiaryEntry.Info.AddRange([
				// Sets the spawning conditions of this NPC that is listed in the bestiary.
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Underground,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,

				// Sets the description of this NPC that is listed in the bestiary.
				new FlavorTextBestiaryInfoElement("Mods.ExampleMod.Bestiary.ExampleWormHead")
            ]);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Main.EntitySpriteDraw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, null, drawColor, NPC.rotation, TextureAssets.Npc[NPC.type].Value.Size() / 2f, NPC.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void Init()
        {
            // Set the segment variance
            // If you want the segment length to be constant, set these two properties to the same value
            MinSegmentLength = MaxSegmentLength = 150;
            CanFly = true;
            
            //AdditionalFollowDistance = 2f;
            CommonWormInit(this);
        }

        // This method is invoked from ExampleWormHead, ExampleWormBody and ExampleWormTail
        internal static void CommonWormInit(Worm worm)
        {
            // These two properties handle the movement of the worm
            worm.MoveSpeed = 14f;
            worm.Acceleration = 0.1f;
        }

        public override void AI()
        {

            int XTarg = (int)Opus.Sine(40, (Main.maxTilesX - 40), 0.0001f);


            int YTarg = (int)Opus.Sine((Main.UnderworldLayer - ModContent.GetInstance<BorderTerrainGeneration>().height()), (Main.UnderworldLayer), 0.000001f);

            Point Targ = new Point(XTarg, YTarg);
            Vector2 targetPos = Targ.ToWorldCoordinates();

            ForcedTargetPosition = TargetPlayer ? null : targetPos;

            if (IsNowBoss)
            {
                NPC.boss = true;
                NPC.npcSlots = 20f;

                Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/UnfinishedBoss2");
                TargetPlayer = NPC.life <= NPC.lifeMax / 2;
                
            }
            else
            {
                NPC.boss = false;
                NPC.npcSlots = 1f;

                Music =  -1;

                TargetPlayer = false;
                
            }
        }
        bool TargetPlayer = false;
        bool IsNowBoss = false;
        void Awaken()
        {
            IsNowBoss = true;
            SoundEngine.PlaySound(MoonlordWarnings.LaserWarning, NPC.Center);
            NPC.netUpdate = true;
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            if (!IsNowBoss)
            {
                Awaken();
            }
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (!IsNowBoss)
            {
                Awaken();
            }
        }
    }

    internal class BehemothBody : WormBody
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Hide = true // Hides this NPC from the Bestiary, useful for multi-part NPCs whom you only want one entry.
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            NPCID.Sets.RespawnEnemyID[Type] = ModContent.NPCType<BehemothHead>();
        }

        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.DiggerBody);
            NPC.width = NPC.height = 100;
            NPC.life = NPC.lifeMax = 600000;
            NPC.defense = 1000;
            NPC.HitSound = DTAssetLib.Charge.WoodyTick with { Pitch = -1f };
            NPC.noGravity = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
        }

        public override bool CheckActive()
        {
            return false;
        }


        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Main.EntitySpriteDraw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, null, drawColor, NPC.rotation, TextureAssets.Npc[NPC.type].Value.Size() / 2f, NPC.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void Init()
        {
            AdditionalFollowDistance = -40;
            BehemothHead.CommonWormInit(this);
        }
    }

    internal class BehemothTail : WormTail
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Hide = true // Hides this NPC from the Bestiary, useful for multi-part NPCs whom you only want one entry.
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            NPCID.Sets.RespawnEnemyID[Type] = ModContent.NPCType<BehemothHead>();
        }

        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.DiggerTail);
            NPC.width = NPC.height = 100;
            NPC.life = NPC.lifeMax = 600000;
            NPC.defense = 1000;
            NPC.HitSound = DTAssetLib.Charge.WoodyTick with { Pitch = -1f };
            NPC.noGravity = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Main.EntitySpriteDraw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, null, drawColor, NPC.rotation, TextureAssets.Npc[NPC.type].Value.Size() / 2f, NPC.scale, SpriteEffects.None, 0);
            return false;
        }

        public override bool CheckActive()
        {
            return false;
        }


        public override void Init()
        {
            AdditionalFollowDistance = -40;
            BehemothHead.CommonWormInit(this);
        }
    }
}