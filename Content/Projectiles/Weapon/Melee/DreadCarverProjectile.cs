using System;
using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using BreadLibrary.Core.Graphics.Spritebatch;
using BreadLibrary.Core.ScreenShake;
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
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace DestroyerTest.Content.Projectiles.Weapon.Melee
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

    [JITWhenModsEnabled(DTCrossMod.CallOfVoidName)]
    [ExtendsFromMod(DTCrossMod.CallOfVoidName)]

    public class DreadCarverProjectile : ModProjectile
    {
        public static Asset<Texture2D> Outline;
        public override void SetStaticDefaults()
        {
            Outline = ModContent.Request<Texture2D>(DTAssetLib.ExtrasPath + "/DreadCarverFade");
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            Projectile.ownerHitCheck = true;
        }


        float BackOpacity = 0.5f;
        float BackScale = 1f;

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects fx = Owner.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float offset = Owner.direction == 1 ? 0f : MathHelper.PiOver2;

            Main.EntitySpriteDraw(DTAssetLib.ShineFlare.Value, ShinePT - Main.screenPosition, null, Color.CornflowerBlue with { A = 0 } * 0.7f * BackOpacity, 0f, DTAssetLib.ShineFlare.Value.Size() / 2, Opus.Sine(0.5f, 0.2f, 0.8f) * Projectile.scale * BackScale, SpriteEffects.None);

            Main.EntitySpriteDraw(Outline.Value, Projectile.Center - Main.screenPosition, null, Color.CornflowerBlue with { A = 0 } * 0.3f * BackOpacity, Projectile.rotation + offset, Outline.Value.Size() / 2, Projectile.scale * 1.1f  * BackScale, fx);
            Main.EntitySpriteDraw(Outline.Value, Projectile.Center - Main.screenPosition, null, Color.CornflowerBlue with { A = 0 } * BackOpacity, Projectile.rotation + offset, Outline.Value.Size() / 2, Projectile.scale * BackScale, fx);

            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, Color.White) with { effect = fx, rotation = Projectile.rotation + offset });
            return false;
        }


        public Player Owner;
        public const float MaxExtendDistance = 400f;
        float Amplitude = 40f;
        float angle = 0f;

        Vector2 ShinePT = Vector2.Zero;

        public override void AI()
        {
            Projectile.ai[2]++;
            Owner = Main.player[Projectile.owner];

            angle = Owner.MountedCenter.AngleTo(Main.MouseWorld);

            Projectile.direction = Math.Sign(Owner.MountedCenter.DirectionTo(Main.MouseWorld).X);

            Projectile.scale = Owner.GetAdjustedItemScale(Owner.HeldItem);
            Owner.heldProj = Projectile.whoAmI;


            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, angle - MathHelper.PiOver2);

            float Modifier = 0.02f * Owner.GetTotalAttackSpeed(DamageClass.Melee);
            float Speed = 0.04f + Modifier;

            Amplitude = 30f * Owner.GetAdjustedItemScale(Owner.HeldItem);

            float MaxDist = 65f * Owner.GetAdjustedItemScale(Owner.HeldItem);

            //See Corona Breaker's projectile for the original implementation of this.
            float Prog = Projectile.ai[2] / (float)Owner.itemTimeMax;

            float x = MathHelper.Lerp(8f * Owner.GetAdjustedItemScale(Owner.HeldItem), MaxDist, Utilities.Convert01To010(Prog));

            float useAmp = MathHelper.Lerp(Amplitude * 0.1f, Amplitude, Utilities.Convert01To010(Prog));

            float y = Projectile.direction == 1 ? MathHelper.Lerp(-useAmp, useAmp, Prog) : MathHelper.Lerp(useAmp, -useAmp, Prog);

            Vector2 offset = new Vector2(x * Projectile.scale, y);

            Vector2 target = Owner.MountedCenter + offset.RotatedBy(angle);

            Projectile.rotation = Owner.MountedCenter.AngleTo(target) + MathHelper.PiOver4;

            Projectile.Center = Owner.MountedCenter + offset.RotatedBy(angle);

            ShinePT = Owner.MountedCenter + offset.RotatedBy(angle) * 2f;

            Rectangle dustRect = Utils.CenteredRectangle(Owner.MountedCenter + offset.RotatedBy(angle) * 2f, new Vector2(16f * Projectile.scale));

            Vector2 dustVelocity = new Vector2(-0.5f, -2f).RotatedBy(MathHelper.Lerp(0f, MathHelper.TwoPi, Prog));

            Spark spark = new();
            spark.PrepareSpark(Main.rand.NextVector2FromRectangle(dustRect), dustVelocity, dustVelocity.ToRotation() + MathHelper.PiOver2, Color.CornflowerBlue, 0.4f, false, 30, SparkDrawMode.Additive, 2f);
            ParticleEngine.BehindProjectiles.Add(spark, PixelLayer.AboveTiles);

            for (int i = 0; i < 3; i++)
            {
                PointGlowPreMultiplied prt = new();
                prt.Initialize(Main.rand.NextVector2FromRectangle(dustRect), dustVelocity * 0.1f, Color.CornflowerBlue * 0.5f, 1f, 40, true);
                ParticleEngine.BehindProjectiles.Add(prt);
            }

            /*
            var dust = Dust.NewDustDirect(dustRect.TopLeft(), dustRect.Width, dustRect.Height, DustID.FireworksRGB, dustVelocity.X, dustVelocity.Y, 0, Color.NavajoWhite);
            dust.noGravity = true;

            Vector2 dustVelocity2 = new Vector2(-0.5f, 1f).RotatedBy(MathHelper.Lerp(0f, MathHelper.TwoPi, Prog));
            var dust2 = Dust.NewDustDirect(dustRect.TopLeft(), dustRect.Width, dustRect.Height, DustID.FireworksRGB, dustVelocity2.X, dustVelocity2.Y, 0, Color.CornflowerBlue, 0.7f);
            dust2.noGravity = true;
            */

            if (Projectile.ai[2] > Owner.itemTimeMax * 0.6f)
            {
                BackScale = MathHelper.Lerp(1f, 1.6f, (Projectile.ai[2] - Owner.itemTimeMax * 0.6f) / (Owner.itemTimeMax * 0.4f));
                BackOpacity = MathHelper.Lerp(0.5f, 0f, (Projectile.ai[2] - Owner.itemTimeMax * 0.6f) / (Owner.itemTimeMax * 0.4f));
            }

            if (Projectile.ai[2] > Owner.itemTimeMax)
            {
                Projectile.Kill();
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 st = Projectile.Center + -(TextureAssets.Projectile[Type].Size() / 2).RotatedBy(Projectile.rotation + MathHelper.PiOver2) * Projectile.scale;
            Vector2 en = Projectile.Center + (TextureAssets.Projectile[Type].Size() / 2).RotatedBy(Projectile.rotation + MathHelper.PiOver2) * Projectile.scale;

            float c = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), st, en, 20f * Projectile.scale, ref c))
            {
                return true;
            }
          
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/SwordSounds/PiercingHit") with { Pitch = -0.1f, PitchVariance = 0.2f, MaxInstances = 0, Volume = 1.8f }, target.Center);
            //SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/TPHit") with { Pitch = 1f, PitchVariance = 0.2f, MaxInstances = 0, Volume = 0.7f }, target.Center);
            //SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/TPHit") with { Pitch = 0.7f, PitchVariance = 0.2f, MaxInstances = 0, Volume = 0.7f }, target.Center);

            //SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/TenebrisSniperRifleExplosion") with { Pitch = 0, PitchVariance = 0.2f, MaxInstances = 0, Volume = 2 }, target.Center);


            if (DTConfig.instance.ScreenshakeEffects)
            {
                ScreenShakeSystem.ShakeAt(target.Center, 10f, 15);
            }

            for (int i = 0; i < 12; i++)
            {
                PointGlowPreMultiplied FX = new();
                FX.Initialize(target.Center, target.Center.DirectionFrom(Owner.Center).RotatedByRandom(0.2f) * (Main.rand.NextFloat(10f, 18f) * Owner.GetTotalAttackSpeed(DamageClass.Melee)), Color.CornflowerBlue, 1, 15, true);
                ParticleEngine.Particles.Add(FX);

                HeatseekerSilohSpark spark = new();
                spark.PrepareSpark(target.Center, target.Center.DirectionFrom(Owner.Center).RotatedByRandom(0.2f) * (Main.rand.NextFloat(10f, 20f) * Owner.GetTotalAttackSpeed(DamageClass.Melee)), target.Center.DirectionFrom(Owner.Center).ToRotation() + MathHelper.PiOver2, Color.CornflowerBlue, 0.5f, false, 15, SparkDrawMode.Additive, 4f);
                ParticleEngine.Particles.Add(spark);
            }

            for (int i = 0; i < 8; i++)
            {
                Spark spark = new();
                spark.PrepareSpark(target.Center, (angle + Main.rand.NextFloat(-0.2f, 0.2f)).ToRotationVector2() * (Main.rand.NextFloat(-20f, 20f)), Projectile.rotation + MathHelper.PiOver2, Color.Orange, 0.3f, false, 15, SparkDrawMode.Additive, 5f);
                ParticleEngine.Particles.Add(spark);

                /*
                Spark spark2 = new();
                spark2.PrepareSpark(target.Center, (angle + Main.rand.NextFloat(-0.2f, 0.2f)).ToRotationVector2() * (Main.rand.NextFloat(-20f, -10f)), Projectile.rotation + MathHelper.PiOver2, Color.Red, 0.3f, true, 60, SparkDrawMode.AlphaBlend, 1f);
                ParticleEngine.Particles.Add(spark2);
                */
            }

            Vector2 rand = new Vector2(Main.rand.NextFloat(100f, 900f), 0f).RotatedByRandom(MathHelper.TwoPi);
            Vector2 rand2 = new Vector2(Main.rand.NextFloat(20f, 30f), 0f).RotatedByRandom(MathHelper.TwoPi);
            Projectile.NewProjectile(Projectile.GetSource_OnHit(target), target.Center + rand, rand2, ModContent.ProjectileType<DreadCarverPhantom>(), Projectile.damage, 6, Projectile.owner);
        }
    }
}