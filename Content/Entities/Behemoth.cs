using System.IO;
using BreadLibrary.Core.ScreenShake;
using BreadLibrary.Core.Utilities;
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
    [AutoloadBossHead]
    public class BehemothHead : WormHead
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
            NPC.damage = 2000;
        }

        public override void BossHeadRotation(ref float rotation)
        {
            rotation = NPC.rotation;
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
            
            worm.MoveSpeed = 30f;
            worm.Acceleration = 0.1f;
        }

        int direction = 1;

        int upDown = 1;

        float Xamt = 0f;
        float Yamt = 0f;

        public override void AI()
        {
            //Ideal result: Worm performs a figure 8 around the alotted ribbon of the world.
            //Actual result: targeting position gets stuck at either end instead of flipping.
            
            (int, int) bounds = (500, (Main.maxTilesX - 500));
            (int, int) boundsY = ((Main.UnderworldLayer - (ModContent.GetInstance<BorderTerrainGeneration>().height())) + 40, (Main.UnderworldLayer - 40));

            //This is done through linear interpolation because I tried sine and hit had issues of slowing down at both ends, as sine does.
            //Since this is just a target that the worm follows, slowing it down only makes the worm stall on either side of the world.
           



            //direction is like usual. 1 is right, -1 is left.
            if (direction == 1)
            {
                Xamt += 0.00005f;

                //Flip and go the other way when the endpoint is hit.
                if (Xamt >= 1f)
                {
                    direction = -1;
                }
            }
            else
            {
                Xamt -= 0.00005f;

                //Flip again to start over.
                if (Xamt <= 0.00005f)
                {
                    direction = 1;
                }
            }

            //The same is done for the Y. 1 is down, -1 is up.
            if (upDown == 1)
            {
                Yamt += 0.00005f;

                if (Yamt >= 1f)
                {
                    upDown = -1;
                }
            }
            else
            {
                Yamt -= 0.00005f;

                if (Yamt <= 0.00005f)
                {
                    upDown = 1;
                }
            }

            NPC.boss = true;

            int XTarg = (int)MathHelper.Lerp(bounds.Item1, bounds.Item2, Xamt);
            int YTarg = (int)MathHelper.Lerp(boundsY.Item1, boundsY.Item2, Yamt);

            Point Targ = new Point(XTarg, YTarg);
            Vector2 targetPos = Targ.ToWorldCoordinates();

            ForcedTargetPosition = TargetPlayer ? null : targetPos;

            if (IsNowBoss)
            {
                if (MoveSpeed > 16.5f)
                {
                    MoveSpeed -= 0.5f;
                }


                
                
                NPC.npcSlots = 20f;

                Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/Behemoth");
                TargetPlayer = NPC.life <= NPC.lifeMax * 0.5f;
                
            }
            else
            {
                if (!DownedBossSystem.downedLunarBoss)
                {
                    NPC.dontTakeDamage = true;
                    NPC.immortal = true;
                }

                if (Main.rand.NextBool(400))
                {
                    SoundEngine.PlaySound(SoundID.Zombie95 with { Pitch = -1f }, NPC.Center);

                }

                NPC.npcSlots = 1f;

                Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/RiftEmptiness");

                TargetPlayer = false;
                
            }
        }
        bool TargetPlayer = false;
        public bool IsNowBoss = false;
        public void Awaken(Player p)
        {
            IsNowBoss = true;
            SoundEngine.PlaySound(MoonlordWarnings.LaserWarning2, p.Center);
            ScreenShakeSystem.Shake(10, 180);
            NPC.netUpdate = true;
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            if (!IsNowBoss && DownedBossSystem.downedLunarBoss)
            {
                Awaken(player);
            }
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (!IsNowBoss && DownedBossSystem.downedLunarBoss)
            {
                Awaken(Main.player[projectile.owner]);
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

        BehemothHead head = null;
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
            NPC.damage = 2000;
            
            
        }
        
        public override void OnSpawn(IEntitySource source)
        {
            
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

        public override void AI()
        {
            base.AI();
            if (!DownedBossSystem.downedLunarBoss)
            {
                NPC.dontTakeDamage = true;
                NPC.immortal = true;
            }


            if (head == null)
            {
                if (NPC.realLife > 0 && NPC.realLife < Main.maxNPCs)
                {
                    if (Main.npc[(int)NPC.realLife].type == ModContent.NPCType<BehemothHead>())
                    {
                        head = Main.npc[(int)NPC.realLife].ModNPC as BehemothHead;
                    }
                }
            }
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            if (head == null)
            {
                return;
            }

            if (!head.IsNowBoss && DownedBossSystem.downedLunarBoss)
            {
                head.Awaken(player);
            }
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (head == null)
            {
                return;
            }

            if (!head.IsNowBoss && DownedBossSystem.downedLunarBoss)
            {
                head.Awaken(Main.player[projectile.owner]);
            }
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

        BehemothHead head = null;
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
            NPC.damage = 2000;
        }
        public override void OnSpawn(IEntitySource source)
        {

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

        
        public override void AI()
        {
            base.AI();

            if (!DownedBossSystem.downedLunarBoss)
            {
                NPC.dontTakeDamage = true;
                NPC.immortal = true;
            }

            if (head == null)
            {
                if (NPC.realLife > 0 && NPC.realLife < Main.maxNPCs)
                {
                    if (Main.npc[(int)NPC.realLife].type == ModContent.NPCType<BehemothHead>())
                    {
                        head = Main.npc[(int)NPC.realLife].ModNPC as BehemothHead;
                    }
                }
            }
        }


        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            if (head == null)
            {
                return;
            }

            if (!head.IsNowBoss && DownedBossSystem.downedLunarBoss)
            {
                head.Awaken(player);
            }
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (head == null)
            {
                return;
            }

            if (!head.IsNowBoss && DownedBossSystem.downedLunarBoss)
            {
                head.Awaken(Main.player[projectile.owner]);
            }
        }
    }
}