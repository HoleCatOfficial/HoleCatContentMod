using System;
using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using BreadLibrary.Core.Graphics.Spritebatch;
using BreadLibrary.Core.Utilities;
using DestroyerTest.Common;
using DestroyerTest.Content.Dusts;
using DestroyerTest.Content.MeleeWeapons.Flails;
using DestroyerTest.Content.Particles;
using DestroyerTest.Content.Projectiles.Weapon.Thrower;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DestroyerTest.Content.Projectiles.Weapon.Melee.Flail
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

    //This is, in my honest opinion, one of the prime offenders for vibe-coding.
    //I could not tell you with any certainty what this projectile did in its last version.
    //Attempts were made in the process of redoing this to utilize Lissajous curves and to try and manufacture a sine value from amplitude and time alone.
    //They all ended up in faliure, and I was fetting rather frustrated when it dawned on me.
    //I can just make the projectile last one usage of the item and use a sine bounce utility.


    public class CoronaBreakerProjectile : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;
        public string AssetRoot = "DestroyerTest/Content/Projectiles/Weapon/Melee/Flail";

        //If you haven't already observed on the example mod, it's a good idea to load textures you need once instead of every draw.
        //I rarely see this done, unfortunately, so I don't do it much myself.
        public static Asset<Texture2D> Head;
        public static Asset<Texture2D> Handle;
        public static Asset<Texture2D> Chain;
        public static Asset<Texture2D> Segment1;
        public static Asset<Texture2D> Segment2;
        public override void SetStaticDefaults()
        {
            Head = ModContent.Request<Texture2D>($"{AssetRoot}/CoronaBreakerHead");
            Handle = ModContent.Request<Texture2D>($"{AssetRoot}/CoronaBreakerHandle");
            Chain = ModContent.Request<Texture2D>($"{AssetRoot}/CoronaBreakerChain");
            Segment1 = ModContent.Request<Texture2D>($"{AssetRoot}/CoronaBreakerSegment1");
            Segment2 = ModContent.Request<Texture2D>($"{AssetRoot}/CoronaBreakerSegment2");
        }


        bool up = false;
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            /*
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 60;
            */

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            up = Main.rand.NextBool();
            //Randomizing the amplitude gives the best results for emulating the Solar Flare's behaviour.
            Amplitude = Main.rand.NextFloat(50f, 150f);
        }

        public void DrawChain()
        {
            SpriteBatch spriteBatch = Main.spriteBatch;
            var Cap = spriteBatch.Capture();
            spriteBatch.End();
            Cap.SamplerState = SamplerState.PointWrap;

            spriteBatch.Begin(Cap);
            spriteBatch.Draw(Chain.Value, Body.Start - Main.screenPosition, new Rectangle(0, 0, Chain.Value.Width, (int)Body.GetLineLength), Color.White, Body.GetLineRotation - MathHelper.PiOver2, new Vector2(Chain.Value.Width, 0f) / 2, new Vector2(1f, 1f), SpriteEffects.None, 0);
            spriteBatch.ResetToDefault();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawChain();

            Opus.StartSpriteBatchWithBlending(Main.spriteBatch, BlendState.Additive, SpriteSortMode.Immediate);
            
            for (int i = 1; i < BodyPoints.Length; i++)
            {
                Main.EntitySpriteDraw(DTAssetLib.PointGlowPreMultiplied.Value, BodyPoints[i] - Main.screenPosition, null, ColorLib.Rift, 0f, DTAssetLib.PointGlowPreMultiplied.Value.Size() / 2, Projectile.scale * 2f, SpriteEffects.None);
            }

            Opus.ReturnToDefaultDrawing(Main.spriteBatch);

            Main.EntitySpriteDraw(Handle.Value, (Body.Start + (Body.GetLineRotation.ToRotationVector2() * 20)) - Main.screenPosition, null, Color.White, Body.GetLineRotation + MathHelper.PiOver2, Handle.Value.Size() / 2, Projectile.scale, SpriteEffects.None);

            Main.EntitySpriteDraw(Segment2.Value, BodyPoints[2] - Main.screenPosition, null, Color.White, Body.GetLineRotation + MathHelper.PiOver2, Segment2.Value.Size() / 2, Projectile.scale, SpriteEffects.None);
            Main.EntitySpriteDraw(Segment1.Value, BodyPoints[1] - Main.screenPosition, null, Color.White, Body.GetLineRotation + MathHelper.PiOver2, Segment1.Value.Size() / 2, Projectile.scale, SpriteEffects.None);
            Main.EntitySpriteDraw(Segment2.Value, BodyPoints[4] - Main.screenPosition, null, Color.White, Body.GetLineRotation + MathHelper.PiOver2, Segment2.Value.Size() / 2, Projectile.scale, SpriteEffects.None);
            Main.EntitySpriteDraw(Segment1.Value, BodyPoints[3] - Main.screenPosition, null, Color.White, Body.GetLineRotation + MathHelper.PiOver2, Segment1.Value.Size() / 2, Projectile.scale, SpriteEffects.None);
            Main.EntitySpriteDraw(Head.Value, Body.End - Main.screenPosition, null, Color.White, Body.GetLineRotation + MathHelper.PiOver2, Head.Value.Size() / 2, Projectile.scale, SpriteEffects.None);
            return false;
        }


        public Player Owner;
        public Line Body;
        public Vector2[] BodyPoints;
        public Vector2[] OldBodyPoints;
        public const float MaxExtendDistance = 400f;
        float Amplitude;

        public override void AI()
        {
            Projectile.ai[2]++;
            Owner = Main.player[Projectile.owner];
            Body = new Line(Owner.MountedCenter, Projectile.Center);

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            OldBodyPoints = BodyPoints;
            

            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Body.GetLineRotation - MathHelper.PiOver2);

            float Modifier = 0.02f * Owner.GetTotalAttackSpeed(DamageClass.Melee);
            float Speed = 0.04f + Modifier;

            
         
            //Simple check for how far along we are in the usage of the item, but integral to the function.
            float Prog = Projectile.ai[2] / (float)Owner.itemTimeMax;

            //X bounces, as is seen in the Solar Flare. It goes from 0 to 1 to 0.
            //The Bakery conveniently has a utility for this, but once tmod 1.4.5 comes out, there is a utilitity of the same nature in the base game's code that will render it redundant.
            float x = MathHelper.Lerp(10f, MaxExtendDistance * Owner.GetTotalAttackSpeed< DTTrueMeleeClass>(), Utilities.Convert01To010(Prog));

            //If only the amplitude was used, the flail would be parallel with the player's spine at the beginning and end of the swing.
            //This is because the amplitude is at its maximum positive and negative values at the beginning and end of the swing, respectively.
            //By reducing the amplitude by 90% at the beginning and end, we get that nice sweeping arc.
            float useAmp = MathHelper.Lerp(Amplitude * 0.1f, Amplitude, Utilities.Convert01To010(Prog));

            //The Y was the simplest, since when looked at individually, it's just a linear incrementation or decrementation.
            //Though of course, for correct functionality, Linear Interpolation is used.
            //Upward swings are perfectly mirrored, so simply inverting the beginning and end values is all that needs to be done.
            float y = up ? MathHelper.Lerp(-useAmp, useAmp, Prog) : MathHelper.Lerp(useAmp, -useAmp, Prog);

            //I find it really satisfying to be able to pack so much math into a single line. It's so clean.
            Vector2 offset = new Vector2(x, y);

            Projectile.Center = Owner.MountedCenter + offset.RotatedBy(Owner.MountedCenter.AngleTo(Main.MouseWorld));

            BodyPoints = Body.GetPointsAlongLine(5);

            if (OldBodyPoints != null)
            {
                float length = MathHelper.Lerp(1f, 2f, Utilities.Convert01To010(Prog));
                for (int i = 1; i < BodyPoints.Length; i++)
                {
                    

                    HeatseekerSilohSpark spark = new();
                    spark.PrepareSpark(BodyPoints[i], BodyPoints[i].DirectionTo(OldBodyPoints[i]), BodyPoints[i].AngleTo(OldBodyPoints[i]) + MathHelper.PiOver2, ColorLib.Rift, 0.5f, false, 20, SparkDrawMode.Additive, length);
                    ParticleEngine.BehindProjectiles.Add(spark, PixelLayer.AboveTiles);
                }
            }

            if (Projectile.ai[2] > Owner.itemTimeMax)
            {
                Projectile.Kill();
            }
        }

        public override void EmitEnchantmentVisualsAt(Vector2 boxPosition, int boxWidth, int boxHeight)
        {

            boxWidth = 16;
            boxHeight = 16;
            Vector2 Offset = new Vector2(boxWidth / 2, boxHeight / 2);

            if (Projectile.ai[2] > 10)
            {
                foreach (Vector2 p in BodyPoints)
                {
                    if (p != BodyPoints[0])
                    {
                        boxPosition = p - Offset;
                    }
                }
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            foreach (Vector2 p in BodyPoints)
            {
                for (int i = 1; i < BodyPoints.Length; i++)
                {
                    Vector2 point1 = BodyPoints[i - 1];
                    Vector2 point2 = BodyPoints[i];
                    if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), point1, point2))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        //I may rework this because I don't like the functionality of the item as-is.
        public bool Strike = false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ImpactCracks cracks = new();
            cracks.Prepare(target.Center, ColorLib.Rift, 1f);
            ParticleEngine.BehindProjectiles.Add(cracks);

            SoundEngine.PlaySound(DTAssetLib.Charge.RiftFlailTick with { Pitch = -0.2f, PitchVariance = 0.3f, MaxInstances = 0 }, target.Center);

            Opus.RadialSpreadProjectileRandom(ModContent.ProjectileType<RiftStarFriendly>(), 2, target.Center, Projectile.damage / 2, 2, 8f);
        }
    }
}