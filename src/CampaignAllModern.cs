using System;
using System.Collections.Generic;
using GHPC;
using GHPC.Mission;
using HarmonyLib;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(CampaignAllModern.CampaignAllModernMod), "Campaign All Modern", "1.1.1", "Antigravity")]
[assembly: MelonGame("Radian Simulations LLC", "GHPC")]

namespace CampaignAllModern
{
    public class CampaignAllModernMod : MelonMod
    {
        internal static MelonPreferences_Entry<bool> Enabled;
        internal static MelonPreferences_Entry<bool> CampaignOnly;
        internal static MelonPreferences_Entry<bool> LogSwaps;

        private static readonly System.Random Rng = new System.Random();

        private struct WeightedKey
        {
            public string Key;
            public int Weight;
            public WeightedKey(string key, int weight)
            {
                Key = key;
                Weight = weight;
            }
        }

        // Modern vehicle pools (every key is checked dynamically against UnitPrefabLookupScriptable before use)
        private static readonly WeightedKey[] PactMbtPool = new WeightedKey[]
        {
            new WeightedKey("T14Armata",     25), // T-14 Armata (Unmanned turret + Afghanit APS + 2A82-1M)
            new WeightedKey("T90MPrototype", 25), // T-90M
            new WeightedKey("T72B3A",        20), // T-72B3A (Arena-M APS)
            new WeightedKey("T72M1",         10), // PIL -> T-72B3M (Relikt/UBH + Sosna-U + 3BM60)
            new WeightedKey("T80B",          10), // PIL -> T-80U (Kontakt-5 + Sosna-U + 3BM60)
            new WeightedKey("BMPT72",         5), // BMPT-72 Terminator
            new WeightedKey("ZTZ99A",         5), // ZTZ-99A
        };

        private static readonly WeightedKey[] GdrIfvPool = new WeightedKey[]
        {
            new WeightedKey("BMP2", 100),         // PIL -> BMP-2M (4x Kornet + Super FCS + thermals, keeps infantry support)
        };

        private static readonly WeightedKey[] UssrIfvPool = new WeightedKey[]
        {
            new WeightedKey("BMP2_SA", 100),      // PIL -> BMP-2M (Soviet crew + Kornet + Super FCS, keeps infantry support)
        };

        private static readonly WeightedKey[] GdrReconPool = new WeightedKey[]
        {
            new WeightedKey("BMPT72", 50),
            new WeightedKey("BMP2",   50),
        };

        private static readonly WeightedKey[] UssrReconPool = new WeightedKey[]
        {
            new WeightedKey("BMPT72",  50),
            new WeightedKey("BMP2_SA", 50),
        };

        private static readonly WeightedKey[] UsaMbtPool = new WeightedKey[]
        {
            new WeightedKey("M1A2C",          45), // M1A2C SEPv3
            new WeightedKey("M1IP",           30), // M1A1 mod -> M1A1HA/AIM (CITV + DU Gen3 + M829A3)
            new WeightedKey("ArieteC1",       15), // Ariete C1 PSO
            new WeightedKey("LEO2A8T",        10), // Leopard 2A8 Trophy
        };

        private static readonly WeightedKey[] FrgMbtPool = new WeightedKey[]
        {
            new WeightedKey("LEO2A8T",        55), // Leopard 2A8 Trophy
            new WeightedKey("M1A2C",          25), // M1A2C SEPv3
            new WeightedKey("ArieteC1",       20), // Ariete C1 PSO
        };

        private static readonly WeightedKey[] UsaIfvPool = new WeightedKey[]
        {
            new WeightedKey("PUMAVJTF",  50),      // Puma VJTF (Spike + 30mm ABM, built on Bradley -> infantry safe)
            new WeightedKey("M2BRADLEY", 50),      // M2 Bradley
        };

        private static readonly WeightedKey[] FrgIfvPool = new WeightedKey[]
        {
            new WeightedKey("PUMAVJTF",  85),      // Puma VJTF
            new WeightedKey("M2BRADLEY", 15),      // M2 Bradley
        };

        private static readonly Dictionary<string, WeightedKey[]> PoolByVanillaKey =
            new Dictionary<string, WeightedKey[]>(StringComparer.OrdinalIgnoreCase)
        {
            // ---- GDR MBTs (WWII / 1950s / 1960s / 1970s / 1980s -> 100% modern Pact pool) ----
            { "T3485",    PactMbtPool },
            { "T54A",     PactMbtPool },
            { "T55A",     PactMbtPool },
            { "T72",      PactMbtPool },
            { "T72GILLS", PactMbtPool },
            { "T72ULEM",  PactMbtPool },
            { "T72UV1",   PactMbtPool },
            { "T72UV2",   PactMbtPool },
            { "T72M",     PactMbtPool },
            { "T72M1",    PactMbtPool },

            // ---- USSR MBTs ----
            { "T62",      PactMbtPool },
            { "T64R",     PactMbtPool },
            { "T64A74",   PactMbtPool },
            { "T64A79",   PactMbtPool },
            { "T64A81",   PactMbtPool },
            { "T64A",     PactMbtPool },
            { "T64A84",   PactMbtPool },
            { "T64B81",   PactMbtPool },
            { "T64B",     PactMbtPool },
            { "T64B181",  PactMbtPool },
            { "T64B1",    PactMbtPool },
            { "T80B",     PactMbtPool },

            // ---- GDR IFVs / APCs / Light Recon ----
            { "BMP1",     GdrIfvPool },
            { "BMP1P",    GdrIfvPool },
            { "BMP2",     GdrIfvPool },
            { "BTR60PB",  GdrIfvPool },
            { "PT76B",    GdrReconPool },
            { "BRDM2",    GdrReconPool },

            // ---- USSR IFVs / APCs / Light Recon ----
            { "BMP1_SA",    UssrIfvPool },
            { "BMP1P_SA",   UssrIfvPool },
            { "BMP2_SA",    UssrIfvPool },
            { "BTR60PB_SA", UssrIfvPool },
            { "BTR70",      UssrIfvPool },
            { "BRDM2_SA",   UssrReconPool },

            // ---- USA MBTs ----
            { "M60A1",       UsaMbtPool },
            { "M60A1AOS",    UsaMbtPool },
            { "M60A1RISEP77",UsaMbtPool },
            { "M60A1RISEP",  UsaMbtPool },
            { "M60A3",       UsaMbtPool },
            { "M60A3TTS",    UsaMbtPool },
            { "M1",          UsaMbtPool },
            { "M1IP",        UsaMbtPool },

            // ---- USA IFVs / APCs ----
            { "M113",          UsaIfvPool },
            { "M2BRADLEY",     UsaIfvPool },
            { "M2BRADLEY(ALT)",UsaIfvPool },

            // ---- FRG MBTs (including all 2025/2026 Leopard 1A3/1A4/2A1/2A2/2A3 keys) ----
            { "LEO1A1",   FrgMbtPool },
            { "LEO1A1A2", FrgMbtPool },
            { "LEO1A1A3", FrgMbtPool },
            { "LEO1A1A4", FrgMbtPool },
            { "LEO1A3",   FrgMbtPool },
            { "LEO1A3A1", FrgMbtPool },
            { "LEO1A3A2", FrgMbtPool },
            { "LEO1A3A3", FrgMbtPool },
            { "LEO1A4",   FrgMbtPool },
            { "LEO2",     FrgMbtPool },
            { "LEO2A1",   FrgMbtPool },
            { "LEO2A2",   FrgMbtPool },
            { "LEO2A3",   FrgMbtPool },

            // ---- FRG IFVs / APCs / Recon ----
            { "M113G",            FrgIfvPool },
            { "MARDERA1",         FrgIfvPool },
            { "MARDERA1_NO_ATGM", FrgIfvPool },
            { "MARDERA1PLUS",     FrgIfvPool },
            { "MARDER1A2",        FrgIfvPool },
            { "LuchsA1",          FrgIfvPool },
            { "LuchsA2",          FrgIfvPool },
        };

        public override void OnInitializeMelon()
        {
            MelonPreferences_Category cat = MelonPreferences.CreateCategory("CampaignAllModern");
            Enabled = cat.CreateEntry<bool>("Enabled", true, description: "Replace all Campaign platoons and single units with modern vehicles.");
            CampaignOnly = cat.CreateEntry<bool>("CampaignOnly", true, description: "Only replace units during Campaign missions (leaves Instant Action / Proving Ground untouched).");
            LogSwaps = cat.CreateEntry<bool>("LogSwaps", true, description: "Log platoon/unit modern replacements to MelonLoader console.");
            MelonLogger.Msg("Campaign All Modern v1.1.0 ready (includes T-14 Armata; patches all Campaign platoons & solo flex spawns).");
        }

        private static bool ShouldRun()
        {
            if (Enabled == null || !Enabled.Value) return false;
            if (CampaignOnly != null && CampaignOnly.Value && !DynamicMissionComposer.CampaignMode) return false;
            return true;
        }

        private static HashSet<string> BuildRegisteredKeySet()
        {
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            UnitPrefabLookupScriptable[] lookups = Resources.FindObjectsOfTypeAll<UnitPrefabLookupScriptable>();
            if (lookups == null) return set;
            for (int i = 0; i < lookups.Length; i++)
            {
                UnitPrefabLookupScriptable lookup = lookups[i];
                if (lookup == null || lookup.AllUnits == null) continue;
                for (int j = 0; j < lookup.AllUnits.Length; j++)
                {
                    UnitPrefabLookupScriptable.UnitPrefabMetadata meta = lookup.AllUnits[j];
                    if (meta != null && !string.IsNullOrEmpty(meta.Name))
                    {
                        set.Add(meta.Name);
                    }
                }
            }
            return set;
        }

        internal static string PickModernReplacement(string originalKey, HashSet<string> registered)
        {
            if (string.IsNullOrEmpty(originalKey)) return originalKey;

            WeightedKey[] pool;
            if (!PoolByVanillaKey.TryGetValue(originalKey, out pool) || pool == null || pool.Length == 0)
            {
                return originalKey;
            }

            List<WeightedKey> valid = new List<WeightedKey>(pool.Length);
            int totalWeight = 0;
            bool checkReg = registered != null && registered.Count > 0;
            for (int i = 0; i < pool.Length; i++)
            {
                if (!checkReg || registered.Contains(pool[i].Key))
                {
                    valid.Add(pool[i]);
                    totalWeight += pool[i].Weight;
                }
            }

            if (valid.Count == 0 || totalWeight <= 0)
            {
                return originalKey;
            }

            int roll = Rng.Next(totalWeight);
            int acc = 0;
            for (int i = 0; i < valid.Count; i++)
            {
                acc += valid[i].Weight;
                if (roll < acc)
                {
                    return valid[i].Key;
                }
            }

            return valid[valid.Count - 1].Key;
        }

        [HarmonyPatch(typeof(DynamicMissionComposer), "SpawnPlatoonAtFlexPoint")]
        private static class PatchSpawnPlatoonAtFlexPoint
        {
            private static void Prefix(ref string[] unitKeys, string platoonName)
            {
                try
                {
                    if (!ShouldRun() || unitKeys == null || unitKeys.Length == 0) return;

                    HashSet<string> registered = BuildRegisteredKeySet();
                    Dictionary<string, string> platoonMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    string[] updated = new string[unitKeys.Length];
                    bool changed = false;

                    for (int i = 0; i < unitKeys.Length; i++)
                    {
                        string orig = unitKeys[i];
                        if (string.IsNullOrEmpty(orig))
                        {
                            updated[i] = orig;
                            continue;
                        }

                        string chosen;
                        if (!platoonMap.TryGetValue(orig, out chosen))
                        {
                            chosen = PickModernReplacement(orig, registered);
                            platoonMap[orig] = chosen;
                        }

                        updated[i] = chosen;
                        if (!string.Equals(orig, chosen, StringComparison.Ordinal))
                        {
                            changed = true;
                        }
                    }

                    if (changed)
                    {
                        if (LogSwaps != null && LogSwaps.Value)
                        {
                            string pLabel = string.IsNullOrEmpty(platoonName) ? "platoon" : platoonName;
                            MelonLogger.Msg("[Platoon] " + pLabel + ": [" + string.Join(", ", unitKeys) + "] -> [" + string.Join(", ", updated) + "]");
                        }
                        unitKeys = updated;
                    }
                }
                catch (Exception ex)
                {
                    MelonLogger.Warning("SpawnPlatoonAtFlexPoint prefix failed: " + ex.Message);
                }
            }
        }

        [HarmonyPatch(typeof(DynamicMissionComposer), "DoSingleUnitFlexSpawn")]
        private static class PatchDoSingleUnitFlexSpawn
        {
            private static void Prefix(ref string unitKey)
            {
                try
                {
                    if (!ShouldRun() || string.IsNullOrEmpty(unitKey)) return;

                    HashSet<string> registered = BuildRegisteredKeySet();
                    string chosen = PickModernReplacement(unitKey, registered);
                    if (!string.Equals(unitKey, chosen, StringComparison.Ordinal))
                    {
                        if (LogSwaps != null && LogSwaps.Value)
                        {
                            MelonLogger.Msg("[Single] " + unitKey + " -> " + chosen);
                        }
                        unitKey = chosen;
                    }
                }
                catch (Exception ex)
                {
                    MelonLogger.Warning("DoSingleUnitFlexSpawn prefix failed: " + ex.Message);
                }
            }
        }
    }
}
