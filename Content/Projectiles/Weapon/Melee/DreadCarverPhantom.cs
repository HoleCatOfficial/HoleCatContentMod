using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using DestroyerTest.Common;
using DestroyerTest.Common.Interfaces;
using DestroyerTest.Content.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace DestroyerTest.Content.Projectiles.Weapon.Melee
{
    public class DreadCarverPhantom : ModProjectile, IHomingProjectile
    {
        bool IHomingProjectile.TracksNPCs => true;

        bool IHomingProjectile.TracksPlayers => false;

        float IHomingProjectile.HomingTurnSpeed => 20f;

        bool IHomingProjectile.UsesHomingAcceleration => true;

        float IHomingProjectile.HomingAccelAmount => 1.3f;

        float IHomingProjectile.HomingMaxAccel => 20f;

        float IHomingProjectile.DetectRadius => 900f;

        bool IHomingProjectile.CanHome => Timer >= 45 && Projectile.timeLeft > 90;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 10;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 420;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        List<(Vector2, float, int)> FlashInfo;

        public override bool PreDraw(ref Color lightColor)
        {
            if (FlashInfo != null && FlashInfo.Count > 1)
            {
                for (int i = 0; i < FlashInfo.Count - 1; i++)
                {
                    (Vector2 pos, float rot, int frame) = FlashInfo[i];
                    var tex = TextureAssets.Projectile[Type].Value;

                    int frameHeight = tex.Height / Main.projFrames[Type];
                    Rectangle frameRect = new Rectangle(
                        0,
                        frameHeight * frame,
                        tex.Width,
                        frameHeight
                    );

                    Vector2 origin = new Vector2(tex.Width / 2f, frameHeight / 2f);

                    float opacity = ((float)i / (float)FlashInfo.Count);

                    Main.EntitySpriteDraw(tex, pos - Main.screenPosition, frameRect, Color.White with { A = 0 } * opacity, rot, origin, Projectile.scale, SpriteEffects.None);
                }
            }

            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, Color.White with { A = 0 } * 0.5f) with { scale = new Vector2(Opus.Sine(1f, 1.3f)) });

            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, Color.White));


            return false;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.Opacity = 0f;
            SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/ChimeIn") with { PitchVariance = 0.3f, MaxInstances = 0 }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.DD2_GhastlyGlaivePierce, Projectile.Center);
        }

        int Timer = 0;
        public override void AI()
        {
            Timer++;

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;

            if (Projectile.frameCounter++ > 2)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Type])
                {
                    Projectile.frame = 0;
                }
            }

            if (Timer % 5 == 0)
            {
                FlashInfo ??= new List<(Vector2, float, int)>();
                FlashInfo.Add((Projectile.Center, Projectile.rotation, Projectile.frame));
            }

            if (FlashInfo != null)
            {
                if (FlashInfo.Count > 5)
                {
                    FlashInfo.RemoveAt(0);
                }
            }

            if (Timer < 30)
            {
                Projectile.Opacity = MathHelper.Lerp(0f, 1f, (float)Timer / 30f);
            }

            if (Timer < 45 || Projectile.timeLeft < 90)
            {
                Projectile.velocity *= 0.94f;
            }
        }

        public override bool? CanHitNPC(NPC target)
        {
            return Timer >= 45 && Projectile.ManualCanHitFriendly(target);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/TPHit") with { Pitch = 0f, PitchVariance = 0.5f, MaxInstances = 0, Volume = 0.5f }, Projectile.Center);
            //SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/DPKill") with { Pitch = -0.5f, PitchVariance = 0.2f, MaxInstances = 0, Volume = 0.2f }, Projectile.Center);
       
            for (int i = 0; i < 12; i++)
            {
                HeatseekerSilohSpark spark = new();
                spark.PrepareSpark(Projectile.Center, Main.rand.NextVector2Circular(9f, 9f), 0f, Color.CornflowerBlue, 0.4f, false, 15, SparkDrawMode.Additive, 2f);
                ParticleEngine.Particles.Add(spark);
            }
        }
    }
}
