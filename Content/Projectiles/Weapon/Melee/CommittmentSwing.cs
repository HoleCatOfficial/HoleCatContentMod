using DestroyerTest.Common;
using DestroyerTest.Content.Buffs;
using DestroyerTest.Content.Projectiles.ParentClasses;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace DestroyerTest.Content.Projectiles.Weapon.Melee
{

    public class CommittmentSwing : BaseBroadswordProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 116;
            Projectile.height = 106;
            SweepColor = Main.DiscoColor;
            SwingSpeed = 0.08f;
            UsesDefaultSweepFX = true;
            UsesFireSweepFX = true;
            SweepScale = 2.5f;

            Glowmask = ModContent.Request<Texture2D>($"{Texture}");
        }

        public override SoundStyle Swing => DTAssetLib.SwordSounds.MagicSwing with { Pitch = Pitch };

        public float Pitch = -1;
        public int HitCount = 0;
        public int HitTimer = 20;
        public override void HitNPCEffects(NPC npc, NPC.HitInfo hit, int damageDone)
        {
            if (hit.Crit)
            {
                SoundEngine.PlaySound(DTAssetLib.Impacts.FlameImpact with { MaxInstances = 0, PitchVariance = 0.4f }, npc.Center);
                npc.AddBuff(ModContent.BuffType<LightInferno>(), 600);
            }
            SoundEngine.PlaySound(DTAssetLib.Impacts.AmbitionChargeBurst with { MaxInstances = 0, Pitch = Pitch }, npc.Center);
            Vector2 toTarg = npc.Center - Owner.Center;
            toTarg.Normalize();

            Projectile.NewProjectile(Projectile.GetSource_FromAI(), npc.Center, (toTarg * (7 * Owner.GetTotalAttackSpeed(DamageClass.Melee))), ModContent.ProjectileType<ContinuumStar>(), Projectile.damage / 2, 5, Projectile.owner);
            if (HitCount < 20)
            {
                HitCount++;
            }
            HitTimer = 60;
        }

        private void DrawSweepFX2()
        {
            Player player = Main.player[Projectile.owner];
           
        }
        public override void DrawUnderBlade()
        {
            DrawSweepFX2();
        }
        public override void DrawOverBlade()
        {

        }

        public int SwingCount = 0;
        public override void OnStartSwing()
        {
            if (HitTimer <= 0)
            {
                if (HitCount > 0)
                {
                    HitCount--;
                }
            }
        }

        public Vector2 swordTip;
        public Line SwordLine;
        public override void ExtraEffects()
        {
            swordTip = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);

            Player player = Main.player[Projectile.owner];

            SwordLine = new Line(player.Center, swordTip);

            SweepColor = Main.DiscoColor;

            /*
            Vector2[] pt = SwordLine.GetPointsAlongLine(30);
            Vector2[] ppt = pt[15..30];

            for (int i = 0; i < 2; i++)
            {
                Dust.NewDustPerfect(ppt[Main.rand.Next(15)], ModContent.DustType<ColorableNeonDust>(), SwordLine.GetLineRotation.ToRotationVector2() * 2, 0, ColorLib.RainbowGradient, 3f);
                //PRTLoader.NewParticle(StellarParticleIndex.ConstitutionParticle, ppt[Main.rand.Next(15)], SwordLine.GetLineRotation.ToRotationVector2() * 2, default, 0.5f);
            }
            */

            if (HitTimer > 0)
            {
                HitTimer--;
            }

            float T = HitCount / 20f;
            Pitch = MathHelper.Lerp(-1, 0, T);
            ScaleMult = MathHelper.Lerp(1f, 2.2f, T);
            SwingSpeed = MathHelper.Lerp(0.08f, 0.2f, T);




            //SparkEdge(Main.player[Projectile.owner], 1f, ColorLib.Wretched3);
        }
    }
}