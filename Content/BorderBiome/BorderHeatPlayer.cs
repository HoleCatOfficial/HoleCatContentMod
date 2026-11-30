using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DestroyerTest.Common;
using DestroyerTest.Content.Buffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static tModPorter.ProgressUpdate;

namespace DestroyerTest.Content.BorderBiome
{
    public class BorderHeatPlayer : ModPlayer
    {
        public int CurrentHeat = 0;
        public int MaxHeat = 1000;

        public float Normalized => (float)CurrentHeat / (float)MaxHeat;

        public int ExhaustionThreshold = 200;
        public int[] DamageThreshold = [400, 600, 800];

        string DeathMessage => Language.GetTextValueWith("Mods.DestroyerTest.CustomDeath.BorderCooked", Player.name);

        public bool IsInCoolingState = false;
        public bool DeepChill = false;

        public override void ResetEffects()
        {

        }

        public float BarOpacity = 0f;
        public static DrawData[] GetBarData(Player player, Color[] BackColors, Color[] FrontColors)
        {
            DrawData backdata = new();
            BorderHeatPlayer heat = player.GetModPlayer<BorderHeatPlayer>();
            backdata.texture = DTAssetLib.Barback.Value;
            backdata.position = (player.MountedCenter + new Vector2(50, 20)) - Main.screenPosition;
            backdata.sourceRect = null;
            backdata.rotation = -MathHelper.PiOver2;
            backdata.color = OpusColorUtils.MultiLerp(heat.Normalized, BackColors) * heat.BarOpacity;
            backdata.scale = new Vector2(1f, 0.5f);

            DrawData frontdata = new();
            frontdata.texture = DTAssetLib.Barfront.Value;
            frontdata.position = (player.MountedCenter + new Vector2(50, 20)) - Main.screenPosition;
            frontdata.sourceRect = null;
            frontdata.rotation = -MathHelper.PiOver2;
            frontdata.color = OpusColorUtils.MultiLerp(heat.Normalized, FrontColors) * heat.BarOpacity;
            frontdata.scale = new Vector2((heat.Normalized), 0.5f);

            return [backdata, frontdata];
        }
        public override void PostUpdateMiscEffects()
        {
            if (CurrentHeat > 0)
            {
                if (BarOpacity < 1)
                {
                    BarOpacity += 0.05f;
                }
            }
            else
            {
                if (BarOpacity > 0)
                {
                    BarOpacity -= 0.05f;
                }
            }

            if (IsInCoolingState)
            {
                CurrentHeat -= 2;
            }
            else
            {


                if (Player.InModBiome<Border>() || Player.ZoneUnderworldHeight || Player.onFire)
                {
                    if (CurrentHeat < MaxHeat)
                    {
                        int interval = DeepChill ? 32 : 12;
                        if (Player.miscCounter % 12 == 0)
                        {
                            int amount = Player.ZoneUnderworldHeight ? (int)MathHelper.Lerp(2, 5, Normalized) : (int)MathHelper.Lerp(1, 3, Normalized);
                            CurrentHeat += amount;
                        }
                    }
                    else
                    {
                        CurrentHeat = MaxHeat;
                    }

                    if (CurrentHeat >= MaxHeat)
                    {
                        Player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral(DeathMessage)), 720000, 0);
                    }
                    else
                    {
                        if (CurrentHeat > ExhaustionThreshold)
                        {
                            Player.AddBuff(ModContent.BuffType<HeatExhaustion>(), 1800);
                        }

                        for (int i = 0; i < 2; i++)
                        {
                            if (CurrentHeat > DamageThreshold[i])
                            {
                                Player.AddBuff(BuffID.OnFire, 300);
                            }
                        }
                    }
                }
                else
                {
                   
                    CurrentHeat--;
                }
            }

            if (CurrentHeat < 0)
            {
                CurrentHeat = 0;
            }
            
            
        }

        public override void UpdateDead()
        {
            CurrentHeat = 0;
        }
    }

    public class BorderHeatDraw : ModSystem
    {
        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            if (Main.LocalPlayer.GetModPlayer<BorderHeatPlayer>().CurrentHeat > 0)
            {
                float Opacity = MathHelper.Lerp(0f, 0.8f, Main.LocalPlayer.GetModPlayer<BorderHeatPlayer>().Normalized);
                float sin = Opus.Sine(1f, 0.9f, 0.2f);
                Texture2D tex = ModContent.Request<Texture2D>(DTAssetLib.ExtrasPath + "/TenebrousConstructBGGlow").Value;

                Main.EntitySpriteDraw(tex, new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), null, Color.OrangeRed with { A = 0 } * Opacity * sin, 0f, tex.Size() / 2, new Vector2(220f, 1.5f), SpriteEffects.None);
            }
        }
    }

    public class BorderHeatMeterDrawLayer : PlayerDrawLayer
    {
        public override Position GetDefaultPosition()
        {
            return new AfterParent(PlayerDrawLayers.BeetleBuff);
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            if (drawInfo.shadow == 0)
            {
                drawInfo.DrawDataCache.Add(BorderHeatPlayer.GetBarData(drawInfo.drawPlayer, [Color.DarkSlateBlue, Color.DarkMagenta, Color.Firebrick, new Color(231, 60, 0)], [Color.SlateBlue, Color.MediumVioletRed, Color.Crimson, Color.OrangeRed])[0]);
                drawInfo.DrawDataCache.Add(BorderHeatPlayer.GetBarData(drawInfo.drawPlayer, [Color.DarkSlateBlue, Color.DarkMagenta, Color.Firebrick, new Color(231, 60, 0)], [Color.SlateBlue, Color.MediumVioletRed, Color.Crimson, Color.OrangeRed])[1]);
            }
        }
    }

    public class BorderHeatGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity =>  true;

        public override void OnConsumeItem(Item item, Player player)
        {
            if (item.type == ItemID.BottledWater)
            {
                player.GetModPlayer<BorderHeatPlayer>().CurrentHeat -= 100;
            }
        }
    }
}
