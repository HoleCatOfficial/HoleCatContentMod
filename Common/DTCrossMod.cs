using System;
using System.Reflection;
using Terraria;
using Terraria.ModLoader;

namespace DestroyerTest.Common
{
    public static class DTCrossMod
    {
        public const string CalamityName = "CalamityMod";
        public static bool CalamityIsLoaded;
        public static Mod CalamityMod;

        public const string FablesName = "CalamityFables";
        public static bool FablesIsLoaded;
        public static Mod FablesMod;

        public const string OrionName = "ConstellationsofOrion";
        public static bool OrionIsLoaded;
        public static Mod OrionMod;

        public const string FargosSoulsName = "FargowiltasSouls";
        public static bool FargosSoulsIsLoaded;
        public static Mod FargosSoulsMod;

        public const string FargosMutantName = "Fargowiltas";
        public static bool FargosMutantIsLoaded;
        public static Mod FargosMutantMod;

        public const string RuptureName = "Rupture";
        public static bool RuptureIsLoaded;
        public static Mod RuptureMod;

        public const string RemnantsName = "Remnants";
        public static bool RemnantsIsLoaded;
        public static Mod RemnantsMod;

        public const string WGIName = "WombatQOL";
        public static bool WGIIsLoaded;
        public static Mod WGIMod;

        public const string CallOfVoidName = "CalamityEntropy";
        public static bool CallOfVoidIsLoaded;
        public static Mod CallOfVoidMod;

        public const string InnoVaultName = "InnoVault";
        public static bool InnoVaultIsLoaded;
        public static Mod InnoVaultMod;


        public static void LoadMods()
        {
            if (ModLoader.HasMod(CalamityName))
            {
                CalamityIsLoaded = ModLoader.TryGetMod(CalamityName, out Mod calamity);
                CalamityMod = calamity;
            }

            if (ModLoader.HasMod(FablesName))
            {
                FablesIsLoaded = ModLoader.TryGetMod(FablesName, out Mod fables);
                FablesMod = fables;
            }

            if (ModLoader.HasMod(OrionName))
            {
                OrionIsLoaded = ModLoader.TryGetMod(OrionName, out Mod orion);
                OrionMod = orion;
            }

            if (ModLoader.HasMod(FargosSoulsName))
            {
                FargosSoulsIsLoaded = ModLoader.TryGetMod(FargosSoulsName, out Mod frgoS);
                FargosSoulsMod = frgoS;
            }

            if (ModLoader.HasMod(FargosMutantName))
            {
                FargosMutantIsLoaded = ModLoader.TryGetMod(FargosMutantName, out Mod frgoM);
                FargosMutantMod = frgoM;
            }


            if (ModLoader.HasMod(RuptureName))
            {
                RuptureIsLoaded = ModLoader.TryGetMod(RuptureName, out Mod rupture);
                RuptureMod = rupture;
            }


            if (ModLoader.HasMod(RemnantsName))
            {
                RemnantsIsLoaded = ModLoader.TryGetMod(RemnantsName, out Mod remnants);
                RemnantsMod = remnants;
            }

            if (ModLoader.HasMod(WGIName))
            {
                WGIIsLoaded = ModLoader.TryGetMod(WGIName, out Mod wgi);
                WGIMod = wgi;
            }


            if (ModLoader.HasMod(CallOfVoidName))
            {
                CallOfVoidIsLoaded = ModLoader.TryGetMod(CallOfVoidName, out Mod callOfVoid);
                CallOfVoidMod = callOfVoid;
            }

            if (ModLoader.HasMod(InnoVaultName))
            {
                InnoVaultIsLoaded = ModLoader.TryGetMod(InnoVaultName, out Mod innoVault);
                InnoVaultMod = innoVault;
            }
        }

        public static void UnloadMods()
        {
            CalamityIsLoaded = false;
            CalamityMod = null;
            FablesIsLoaded = false;
            FablesMod = null;
            OrionIsLoaded = false;
            OrionMod = null;
            FargosSoulsIsLoaded = false;
            FargosSoulsMod = null;
            FargosMutantIsLoaded = false;
            FargosMutantMod = null;
            RuptureIsLoaded = false;
            RuptureMod = null;
            RemnantsIsLoaded = false;
            RemnantsMod = null;
            WGIIsLoaded = false;
            WGIMod = null;
            CallOfVoidIsLoaded = false;
            CallOfVoidMod = null;
            InnoVaultIsLoaded = false;
            InnoVaultMod = null;
        }

        public static bool StealthStrike(this Projectile proj, Player Owner)
        {
            if (CalamityIsLoaded)
            {
                if (CalamityMod.Call("GetStealthProjectile", proj) is bool isStealth && isStealth)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool StealthStrike(this Item item, Player player)
        {
            if (CalamityIsLoaded)
            {
                if (CalamityMod.Call("CanStealthStrike", player) is bool canStealth && canStealth && item.DamageType == DamageClass.Throwing || (CalamityMod.TryFind<DamageClass>("RogueDamageClass", out DamageClass rogueDamageClass) && item.DamageType == rogueDamageClass))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool CallofVoid_AddVoidTouch(NPC NPC, int time, float level, int maxTime = 600, int maxLevel = 10)
        {
            if (CallOfVoidIsLoaded)
            {
                if (CallOfVoidMod.TryFind("EGlobalNPC", out GlobalNPC eglobal))
                {
                    MethodInfo voidtouch = eglobal.GetType().GetMethod("AddVoidTouch", BindingFlags.Public | BindingFlags.Static, null, new Type[] { typeof(NPC), typeof(int), typeof(float), typeof(int), typeof(int) }, null);
                    object[] Params = new object[] { NPC, time, level, maxTime, maxLevel };

                    bool result = (bool)voidtouch.Invoke(null, Params);

                    return result;
                }
            }
            return false;

        }

        public static ModItem GetItem(Mod mod, string itemName)
        {
            if (mod is not null)
            {
                if (ModLoader.HasMod(mod.Name))
                {
                    if (mod.TryFind(itemName, out ModItem item))
                    {
                        return item;
                    }
                }
            }

            return null;
        }

        public static ModProjectile GetProjectile(Mod mod, string projName)
        {
            if (mod is not null)
            {
                if (ModLoader.HasMod(mod.Name))
                {
                    if (mod.TryFind(projName, out ModProjectile proj))
                    {
                        return proj;
                    }
                }
            }
            return null;
        }

        public static ModNPC GetNPC(Mod mod, string npcName)
        {
            if (mod is not null)
            {
                if (ModLoader.HasMod(mod.Name))
                {
                    if (mod.TryFind(npcName, out ModNPC npc))
                    {
                        return npc;
                    }
                }
            }

            return null;
        }


    }

    public class RogueCompatGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public override void SetDefaults(Projectile entity)
        {
            if (DTCrossMod.CalamityIsLoaded)
            {
                if (entity.DamageType == DamageClass.Throwing && DTCrossMod.CalamityMod.TryFind<DamageClass>("RogueDamageClass", out DamageClass rogueDamageClass))
                {
                    entity.DamageType = rogueDamageClass;
                }
            }
        }
    }

    public class RogueCompatGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public override void SetDefaults(Item entity)
        {
            if (DTCrossMod.CalamityIsLoaded)
            {

                if (entity.DamageType == DamageClass.Throwing && DTCrossMod.CalamityMod.TryFind<DamageClass>("RogueDamageClass", out DamageClass rogueDamageClass))
                {
                    entity.DamageType = rogueDamageClass;
                }



            }

        }
    }

    public class DefenseDamageGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public override void SetDefaults(NPC entity)
        {
            if (DTCrossMod.CalamityIsLoaded)
            {
                DTCrossMod.CalamityMod.Call("SetDefenseDamageNPC", entity, true);
            }
        }
    }

    public class AndroombaRegistrationSystem : ModSystem
    {

    }
}