using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using HarmonyLib;
using MelonLoader;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Reticle;
using GHPC;
using GHPC.AI;
using GHPC.Camera;
using GHPC.Crew;
using GHPC.Effects;
using GHPC.Equipment;
using GHPC.Equipment.Optics;
using GHPC.Humans;
using GHPC.Mission;
using GHPC.Mission.Data;
using GHPC.Player;
using GHPC.Thermals;
using GHPC.UI.Menu;
using GHPC.Utility;
using GHPC.Vehicle;
using GHPC.Weaponry;
using GHPC.Weapons;

[assembly: MelonInfo(typeof(T14ArmataMod.T14Mod), "T-14 Armata", "1.8.8", "Custom")]
[assembly: MelonGame("Radian Simulations LLC", "GHPC")]

namespace T14ArmataMod
{
    public static class T14Config
    {
        public static MelonPreferences_Category Category;
        public static MelonPreferences_Entry<bool> Enabled;
        public static MelonPreferences_Entry<bool> AfghanitApsEnabled;
        public static MelonPreferences_Entry<int> AfghanitCharges;
        public static MelonPreferences_Entry<float> AfghanitMaxSpeed;
        public static MelonPreferences_Entry<float> AfghanitArcHalfAngle;
        public static MelonPreferences_Entry<bool> ShowApsHud;
        public static MelonPreferences_Entry<bool> ShowTvdCrosshairGui;
        public static MelonPreferences_Entry<bool> ShowThreatHighlight;
        public static MelonPreferences_Entry<bool> TopAttackAtgmEnabled;
        public static MelonPreferences_Entry<float> ReloadSeconds;
        public static MelonPreferences_Entry<float> ApfsdsPenMm;
        public static MelonPreferences_Entry<float> ApfsdsVelocity;
        public static MelonPreferences_Entry<float> ArmorMultiplier;
        public static MelonPreferences_Entry<bool> ThermalDefaultBlackHot;
        public static MelonPreferences_Entry<float> ThermalTerrainBoost;
        public static MelonPreferences_Entry<int> RwsAmmoCapacity;
        public static MelonPreferences_Entry<float> MaxSpeedKmh;
        public static MelonPreferences_Entry<float> ModelScale;
        public static MelonPreferences_Entry<float> HullOffsetY;
        public static MelonPreferences_Entry<float> HullOffsetZ;
        public static MelonPreferences_Entry<float> TurretOffsetY;
        public static MelonPreferences_Entry<float> TurretOffsetZ;
        public static MelonPreferences_Entry<float> GunOffsetY;
        public static MelonPreferences_Entry<float> GunOffsetZ;

        public static void Init()
        {
            Category = MelonPreferences.CreateCategory("T14Armata", "T-14 Armata Settings");
            Enabled = Category.CreateEntry<bool>("Enabled", true, "Enable T-14 Armata mod");
            AfghanitApsEnabled = Category.CreateEntry<bool>("AfghanitApsEnabled", true, "Enable Afghanit Hard-Kill APS");
            AfghanitCharges = Category.CreateEntry<int>("AfghanitCharges", 10, "Afghanit APS interceptor charges");
            AfghanitMaxSpeed = Category.CreateEntry<float>("AfghanitMaxSpeed", 2500f, "Max projectile speed (m/s) Afghanit can intercept (2500 covers all APFSDS kinetic rounds)");
            AfghanitArcHalfAngle = Category.CreateEntry<float>("AfghanitArcHalfAngle", 115f, "Afghanit horizontal half-arc from turret front (deg, 180=360 deg)");
            ShowApsHud = Category.CreateEntry<bool>("ShowApsHud", true, "Show Afghanit APS HUD badge");
            ShowTvdCrosshairGui = Category.CreateEntry<bool>("ShowTvdCrosshairGui", true, "Show T-90M-style digital TVD crosshair & telemetry overlay in Gunner/RWS TVD");
            ShowThreatHighlight = Category.CreateEntry<bool>("ShowThreatHighlight", true, "Highlight enemy units and infantry actively aiming at your T-14");
            TopAttackAtgmEnabled = Category.CreateEntry<bool>("TopAttackAtgmEnabled", true, "Enable Javelin-style Fire-and-Forget IR Top-Attack mode on 3UBK25 Sokol-V ATGM (toggle in-game with J)");
            ReloadSeconds = Category.CreateEntry<float>("ReloadSeconds", 5.5f, "2A82-1M autoloader cycle time in seconds");
            ApfsdsPenMm = Category.CreateEntry<float>("ApfsdsPenMm_3BM70", 1000f, "3BM70 Vacuum-2 RHA penetration (mm)");
            ApfsdsVelocity = Category.CreateEntry<float>("ApfsdsVelocity", 2050f, "3BM70 Vacuum-2 muzzle velocity (m/s)");
            ArmorMultiplier = Category.CreateEntry<float>("CustomArmorMultiplier", 1.0f, "Overall armor thickness multiplier for T-14 fitted composite & Malachit ERA");
            ThermalDefaultBlackHot = Category.CreateEntry<bool>("ThermalDefaultBlackHot", false, "Start thermal in Black-Hot instead of White-Hot (toggle anytime with LCtrl+T)");
            ThermalTerrainBoost = Category.CreateEntry<float>("ThermalTerrainBoost", 0.35f, "Thermal terrain visibility boost (0.0 = T-90M pure linear, 0.35 = crisp visible hills/terrain + bright targets)");
            RwsAmmoCapacity = Category.CreateEntry<int>("RwsAmmoCapacity", 300, "12.7mm Kord RWS belt capacity");
            MaxSpeedKmh = Category.CreateEntry<float>("MaxSpeedKmh", 78.0f, "T-14 Armata bidirectional max speed forward & reverse (km/h)");
            ModelScale = Category.CreateEntry<float>("ModelScale", 1.0f, "Extra visual model scale multiplier");
            HullOffsetY = Category.CreateEntry<float>("HullOffsetY", 0.0f, "Hull vertical offset (meters)");
            HullOffsetZ = Category.CreateEntry<float>("HullOffsetZ", 0.0f, "Hull forward/back offset (meters)");
            TurretOffsetY = Category.CreateEntry<float>("TurretOffsetY", 0.0f, "Turret vertical offset (meters)");
            TurretOffsetZ = Category.CreateEntry<float>("TurretOffsetZ", 0.0f, "Turret forward/back offset (meters)");
            GunOffsetY = Category.CreateEntry<float>("GunOffsetY", 0.0f, "Gun trunnion vertical offset (meters)");
            GunOffsetZ = Category.CreateEntry<float>("GunOffsetZ", 0.0f, "Gun trunnion forward/back offset (meters)");
        }
    }

    public class T14Mod : MelonMod
    {
        public const string UNIT_KEY = "T14Armata";
        public const string FRIENDLY_NAME = "T-14 Armata";
        public const string DONOR_KEY = "T80B";

        public static string AssetDir;

        public override void OnInitializeMelon()
        {
            T14Config.Init();
            if (!T14Config.Enabled.Value)
            {
                MelonLogger.Msg("[T14Armata] Disabled via config.");
                return;
            }

            string modsDir = Path.GetDirectoryName(typeof(T14Mod).Assembly.Location);
            AssetDir = Path.Combine(modsDir, "T14Armata");

            if (!Directory.Exists(AssetDir))
            {
                MelonLogger.Warning("[T14Armata] Asset directory missing: " + AssetDir);
            }

            T14Patches.Install(HarmonyInstance);
            T14UnitRegistry.RegisterEverywhere();
            CleanupStaleTopdownHudCache(false);
            MelonLogger.Msg("[T14Armata] v1.4.4 initialized (donor=" + DONOR_KEY + ", assets=" + AssetDir + ")");
        }

        internal static void CleanupStaleTopdownHudCache(bool forceDelete)
        {
            try
            {
                string modsDir = Path.GetDirectoryName(typeof(T14Mod).Assembly.Location);
                string binDir = Path.GetDirectoryName(modsDir);
                string topdownDir = Path.Combine(Path.Combine(Path.Combine(binDir, "UserData"), "HitCam"), "topdown");
                if (!Directory.Exists(topdownDir)) return;

                string[] txtFiles = Directory.GetFiles(topdownDir, "T-14Armata*.txt");
                bool stale = forceDelete;
                if (!stale && txtFiles.Length > 0)
                {
                    // Stale if missing _turret.png OR if old cache still lists Gunner/Commander in turret ('|T|')!
                    string[] turretFiles = Directory.GetFiles(topdownDir, "T-14Armata*_turret.png");
                    if (turretFiles.Length == 0)
                    {
                        stale = true;
                    }
                    else
                    {
                        for (int i = 0; i < txtFiles.Length; i++)
                        {
                            string content = File.ReadAllText(txtFiles[i]);
                            if (content.IndexOf("crew|GNR|T|", StringComparison.Ordinal) >= 0 ||
                                content.IndexOf("crew|CMDR|T|", StringComparison.Ordinal) >= 0)
                            {
                                stale = true;
                                break;
                            }
                        }
                    }
                }

                if (stale)
                {
                    string[] allT14 = Directory.GetFiles(topdownDir, "T-14Armata*");
                    int removed = 0;
                    for (int i = 0; i < allT14.Length; i++)
                    {
                        try { File.Delete(allT14[i]); removed++; } catch { }
                    }
                    if (removed > 0)
                    {
                        MelonLogger.Msg("[T14Armata] Cleared " + removed + " stale bottom-left X-Ray HUD cache file(s) so hull & rotating turret regenerate cleanly.");
                    }
                }
            }
            catch { }
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (!T14Config.Enabled.Value) return;
            T14AfghanitAps.CleanupDead();
            T14UnitRegistry.RegisterEverywhere();
        }
    }

    internal static class T14UnitRegistry
    {
        private static readonly FieldInfo SpawnerCacheField = AccessTools.Field(typeof(UnitSpawner), "_prefabLookupCached");
        private static readonly FieldInfo PanelCacheField = AccessTools.Field(typeof(MissionConfigMenuPanel), "_unitKeysByClassCached");

        public static void RegisterEverywhere()
        {
            try
            {
                UnitPrefabLookupScriptable[] lookups = Resources.FindObjectsOfTypeAll<UnitPrefabLookupScriptable>();
                int added = 0;
                if (lookups != null)
                {
                    for (int i = 0; i < lookups.Length; i++)
                    {
                        if (RegisterInLookup(lookups[i])) added++;
                    }
                }
                if (added > 0)
                {
                    ClearCaches();
                    MelonLogger.Msg("[T14Armata] Registered unit key '" + T14Mod.UNIT_KEY + "' in " + added + " lookup asset(s).");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata] RegisterEverywhere failed: " + ex.Message);
            }
        }

        public static bool RegisterInLookup(UnitPrefabLookupScriptable lookup)
        {
            if (lookup == null || lookup.AllUnits == null) return false;

            UnitPrefabLookupScriptable.UnitPrefabMetadata donor = null;
            for (int i = 0; i < lookup.AllUnits.Length; i++)
            {
                UnitPrefabLookupScriptable.UnitPrefabMetadata u = lookup.AllUnits[i];
                if (u == null) continue;
                if (u.Name == T14Mod.UNIT_KEY) return false;
                if (u.Name == T14Mod.DONOR_KEY) donor = u;
            }
            if (donor == null) return false;

            UnitPrefabLookupScriptable.UnitPrefabMetadata meta = new UnitPrefabLookupScriptable.UnitPrefabMetadata();
            meta.Name = T14Mod.UNIT_KEY;
            meta.FriendlyName = T14Mod.FRIENDLY_NAME;
            meta.PrefabReference = CloneAssetRef(donor.PrefabReference);
            meta.BaseAmmoClipsReference = CloneAssetRef(donor.BaseAmmoClipsReference);
            meta.UseDecalLayout = false;
            meta.DecalLayout = donor.DecalLayout;
            meta.Army = donor.Army;
            meta.Class = UnitClass.Tank;
            meta.AlternativeClasses = donor.AlternativeClasses;
            meta.AllowInCustomizer = true;

            List<UnitPrefabLookupScriptable.UnitPrefabMetadata> list =
                new List<UnitPrefabLookupScriptable.UnitPrefabMetadata>(lookup.AllUnits);
            list.Add(meta);
            lookup.AllUnits = list.ToArray();
            return true;
        }

        private static AssetReference CloneAssetRef(AssetReference src)
        {
            if (src == null) return null;
            AssetReference copy = new AssetReference(src.AssetGUID);
            copy.SubObjectName = src.SubObjectName;
            return copy;
        }

        public static void ClearCaches()
        {
            try
            {
                if (SpawnerCacheField != null)
                {
                    UnitSpawner[] spawners = UnityEngine.Object.FindObjectsOfType<UnitSpawner>();
                    if (spawners != null)
                    {
                        for (int i = 0; i < spawners.Length; i++)
                        {
                            SpawnerCacheField.SetValue(spawners[i], null);
                        }
                    }
                }
            }
            catch { }

            try
            {
                if (PanelCacheField != null)
                {
                    MissionConfigMenuPanel[] panels = Resources.FindObjectsOfTypeAll<MissionConfigMenuPanel>();
                    if (panels != null)
                    {
                        for (int i = 0; i < panels.Length; i++)
                        {
                            IDictionary dict = PanelCacheField.GetValue(panels[i]) as IDictionary;
                            if (dict != null) dict.Clear();
                        }
                    }
                }
            }
            catch { }
        }
    }

    internal static class T14Patches
    {
        private static readonly FieldInfo UnitFriendlyNameField = AccessTools.Field(typeof(Unit), "_friendlyName");
        private static readonly FieldInfo UnitUniqueNameField = AccessTools.Field(typeof(Unit), "_uniqueName");
        private static readonly FieldInfo UnitNightVisionField = AccessTools.Field(typeof(Unit), "_nightVisionType");

        public static void Install(HarmonyLib.Harmony harmony)
        {
            try
            {
                MethodInfo spawnerAwake = AccessTools.Method(typeof(UnitSpawner), "Awake");
                if (spawnerAwake != null)
                {
                    harmony.Patch(spawnerAwake, null, new HarmonyMethod(typeof(T14Patches), "SpawnerAwakePostfix"));
                }

                MethodInfo panelOnEnable = AccessTools.Method(typeof(MissionConfigMenuPanel), "OnEnable");
                if (panelOnEnable != null)
                {
                    harmony.Patch(panelOnEnable, new HarmonyMethod(typeof(T14Patches), "PanelOnEnablePrefix"), null);
                }

                MethodInfo getAmmoSets = AccessTools.Method(typeof(MissionConfigMenuPanel), "GetAmmoSetsByUnit");
                if (getAmmoSets != null)
                {
                    harmony.Patch(getAmmoSets, null, new HarmonyMethod(typeof(T14Patches), "GetAmmoSetsPostfix"));
                }

                MethodInfo spawnUnitStr = AccessTools.Method(
                    typeof(UnitSpawner),
                    "SpawnUnit",
                    new Type[] { typeof(string), typeof(UnitMetaData), typeof(WaypointHolder), typeof(Transform) });
                if (spawnUnitStr != null)
                {
                    harmony.Patch(spawnUnitStr, null, new HarmonyMethod(typeof(T14Patches), "SpawnUnitPostfix"));
                }
                else
                {
                    MelonLogger.Warning("[T14Armata] Could not locate UnitSpawner.SpawnUnit(string, ...).");
                }

                MethodInfo liveRoundUpdate = AccessTools.Method(typeof(LiveRound), "DoUpdate", new Type[] { typeof(float) });
                if (liveRoundUpdate != null)
                {
                    harmony.Patch(liveRoundUpdate, new HarmonyMethod(typeof(T14AfghanitAps), "LiveRoundDoUpdatePrefix"), null);
                }

                MethodInfo flirLateUpdate = AccessTools.Method(typeof(FLIRCamera), "LateUpdate");
                if (flirLateUpdate != null)
                {
                    harmony.Patch(
                        flirLateUpdate,
                        new HarmonyMethod(typeof(T14Patches), "FlirLateUpdatePrefix"),
                        new HarmonyMethod(typeof(T14Patches), "FlirLateUpdatePostfix"));
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[T14Armata] Harmony patch installation failed: " + ex);
            }
        }

        private static readonly FieldInfo FlirBlitMatField = AccessTools.Field(typeof(FLIRCamera), "_blitMaterial");
        private static readonly FieldInfo FlirSurfShaderField = AccessTools.Field(typeof(FLIR), "_surfShader");
        private static bool _loggedFlirDiag;
        private static bool _flirPrefixForced;

        private static void FlirLateUpdatePrefix(FLIRCamera __instance)
        {
            _flirPrefixForced = false;
            try
            {
                if (__instance == null || PlayerInput.Instance == null) return;
                Unit cur = PlayerInput.Instance.CurrentPlayerUnit;
                if (cur == null || T14ArmataController.ActivePlayerT14 == null || T14ArmataController.ActivePlayerT14.UnitComp != cur) return;

                CameraSlot active = CameraSlot.ActiveInstance;
                if (active == null || active.IsExterior || active.VisionType != NightVisionType.Thermal) return;

                Material bw = T14MeshAssets.GetMonochromeThermalMaterial();
                if (bw != null && FlirBlitMatField != null)
                {
                    Material curMat = FlirBlitMatField.GetValue(__instance) as Material;
                    if (curMat != bw)
                    {
                        __instance.SetBlitMaterial(bw);
                    }
                }

                // Directly enforce FLIR keyword, CameraIsThermal=1 & _surfShader.maximumLOD=50 without triggering
                // QualitySettings.set_shadows() or ScreenSpaceReflections lookups every frame (prevents green-vehicle glitch at ~0 CPU cost!)
                Shader.EnableKeyword("FLIR");
                Shader.SetGlobalFloat("CameraIsThermal", 1f);
                Shader surfS = (FlirSurfShaderField != null) ? (FlirSurfShaderField.GetValue(null) as Shader) : null;
                if (surfS != null && surfS.maximumLOD != 50) surfS.maximumLOD = 50;
                _flirPrefixForced = true;

                if (!_loggedFlirDiag)
                {
                    _loggedFlirDiag = true;
                    MelonLogger.Msg("[T14Armata][FLIR] Thermal diag: mat=" + (bw != null ? bw.name : "null") +
                        " shader=" + (bw != null && bw.shader != null ? bw.shader.name : "null") +
                        " surfShader=" + (surfS != null ? surfS.name + " (maxLOD=" + surfS.maximumLOD + ")" : "null"));
                }
            }
            catch { }
        }

        private static void FlirLateUpdatePostfix()
        {
            if (!_flirPrefixForced) return;
            _flirPrefixForced = false;
            try
            {
                Shader.DisableKeyword("FLIR");
                Shader.SetGlobalFloat("CameraIsThermal", 0f);
                Shader surfS = (FlirSurfShaderField != null) ? (FlirSurfShaderField.GetValue(null) as Shader) : null;
                if (surfS != null && surfS.maximumLOD != -1) surfS.maximumLOD = -1;
            }
            catch { }
        }

        public static void SpawnerAwakePostfix(UnitSpawner __instance)
        {
            if (__instance != null && __instance.PrefabLookup != null)
            {
                if (T14UnitRegistry.RegisterInLookup(__instance.PrefabLookup))
                {
                    T14UnitRegistry.ClearCaches();
                }
            }
        }

        public static void PanelOnEnablePrefix()
        {
            T14UnitRegistry.RegisterEverywhere();
        }

        public static void GetAmmoSetsPostfix(string unitKey, ref List<AmmoLogisticsScriptable> __result, ref List<int> preferredIndices)
        {
            if (unitKey == T14Mod.UNIT_KEY)
            {
                if (__result != null) __result.Clear();
                if (preferredIndices != null) preferredIndices.Clear();
            }
        }

        public static void SpawnUnitPostfix(string uniqueName, object __result)
        {
            if (uniqueName != T14Mod.UNIT_KEY || __result == null) return;
            Component comp = __result as Component;
            GameObject go = (comp != null) ? comp.gameObject : null;
            if (go == null) return;

            try
            {
                Unit unit = go.GetComponent<Unit>();
                if (unit != null)
                {
                    if (UnitFriendlyNameField != null) UnitFriendlyNameField.SetValue(unit, T14Mod.FRIENDLY_NAME);
                    if (UnitUniqueNameField != null) UnitUniqueNameField.SetValue(unit, T14Mod.UNIT_KEY);
                    if (UnitNightVisionField != null) UnitNightVisionField.SetValue(unit, NightVisionType.Thermal);
                }
                go.name = "T14_Armata";

                if (go.GetComponent<T14ArmataController>() == null)
                {
                    go.AddComponent<T14ArmataController>();
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[T14Armata] SpawnUnitPostfix error: " + ex);
            }
        }
    }

    internal class T14LoadedPart
    {
        public Mesh Mesh;
        public Material[] Materials;
    }

    internal class T14SubmeshSpec
    {
        public int TexIndex;
        public Color Color;
        public float Metallic;
        public float Smoothness;
    }

    internal sealed class T14WheelMeshPart
    {
        public string Name;
        public bool IsRight;
        public Vector3 PivotLocal;
        public float SpinRadius;
        public Mesh Mesh;
        public Material Material;
    }

    internal sealed class T14HullSplitResult
    {
        public Mesh StaticHullMesh;
        public Material[] StaticHullMats;
        public Mesh LeftTrackMesh;
        public Mesh RightTrackMesh;
        public Material LeftTrackMat;
        public Material RightTrackMat;
        public readonly List<T14WheelMeshPart> Wheels = new List<T14WheelMeshPart>();
    }

    internal static class T14MeshAssets
    {
        private struct WheelSplitDef
        {
            public string Name;
            public bool IsRight;
            public float X0, X1, CY, CZ, MaxR, SpinR;
            public WheelSplitDef(string name, bool isRight, float x0, float x1, float cy, float cz, float maxR, float spinR)
            {
                Name = name; IsRight = isRight; X0 = x0; X1 = x1; CY = cy; CZ = cz; MaxR = maxR; SpinR = spinR;
            }
        }

        private static readonly WheelSplitDef[] WheelDefs = new WheelSplitDef[] {
            // Left 7 roadwheels (exact hull.t14mesh sub6 centers)
            new WheelSplitDef("T14_RW_L0", false, -1.55f, -1.07f, 0.393f,  2.520f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_L1", false, -1.55f, -1.07f, 0.393f,  1.630f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_L2", false, -1.55f, -1.07f, 0.393f,  0.757f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_L3", false, -1.55f, -1.07f, 0.393f,  0.004f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_L4", false, -1.55f, -1.07f, 0.393f, -0.755f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_L5", false, -1.55f, -1.07f, 0.393f, -1.514f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_L6", false, -1.55f, -1.07f, 0.393f, -2.284f, 0.355f, 0.3285f),
            // Right 7 roadwheels
            new WheelSplitDef("T14_RW_R0", true,   1.09f,  1.57f, 0.392f,  2.520f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_R1", true,   1.09f,  1.57f, 0.392f,  1.629f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_R2", true,   1.09f,  1.57f, 0.392f,  0.756f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_R3", true,   1.09f,  1.57f, 0.392f,  0.003f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_R4", true,   1.09f,  1.57f, 0.392f, -0.756f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_R5", true,   1.09f,  1.57f, 0.392f, -1.514f, 0.355f, 0.3285f),
            new WheelSplitDef("T14_RW_R6", true,   1.09f,  1.57f, 0.392f, -2.285f, 0.355f, 0.3285f),
            // Front Idlers
            new WheelSplitDef("T14_Idler_L", false, -1.54f, -1.15f, 0.888f,  3.395f, 0.305f, 0.278f),
            new WheelSplitDef("T14_Idler_R", true,   1.17f,  1.56f, 0.889f,  3.395f, 0.305f, 0.278f),
            // Rear Drive Sprockets
            new WheelSplitDef("T14_Sprocket_L", false, -1.63f, -0.96f, 0.873f, -3.264f, 0.385f, 0.325f),
            new WheelSplitDef("T14_Sprocket_R", true,   0.97f,  1.65f, 0.873f, -3.264f, 0.385f, 0.325f)
        };

        private static bool _loaded;
        private static readonly Texture2D[] _textures = new Texture2D[10];
        private static Mesh _hullMesh;
        private static Mesh _turretMesh;
        private static Mesh _gunMesh;
        private static Mesh _staticHullSplitMesh;
        private static Mesh _leftTrackSplitMesh;
        private static Mesh _rightTrackSplitMesh;
        private static readonly List<T14WheelMeshPart> _cachedWheelParts = new List<T14WheelMeshPart>();
        private static bool _hullSplitDone;
        private static Mesh _staticTurretSplitMesh;
        private static Mesh _crwsSplitMesh;
        private static Mesh _crwsGunSplitMesh;
        private static bool _turretSplitDone;
        private static Mesh _unitCubeMesh;
        private static Mesh _unitCylMesh;
        private static Material _templateMat;
        private static Shader _templateShader;
        private static int _donorVisualLayer = 0;
        private static Material _xrayGhostMat;
        private static Material _bwThermalMat;
        private static Texture2D _bwColorRamp;
        private static Texture2D _whitePixel;
        private static Texture2D _opticVignetteTex;
        private static T14SubmeshSpec[] _hullSpecs;
        private static T14SubmeshSpec[] _turretSpecs;
        private static T14SubmeshSpec[] _gunSpecs;
        private static readonly Dictionary<string, Material> _matCache = new Dictionary<string, Material>();
        private static readonly Dictionary<string, Material> _xrayModuleMats = new Dictionary<string, Material>();

        public static int DonorVisualLayer { get { return _donorVisualLayer; } }

        public static Texture2D GetWhitePixel()
        {
            if (_whitePixel != null) return _whitePixel;
            _whitePixel = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            _whitePixel.SetPixel(0, 0, Color.white);
            _whitePixel.Apply();
            _whitePixel.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return _whitePixel;
        }

        // Smooth circular Sosna-U optic tube vignette for Daylight wide zoom (transparent center, opaque black corners!)
        public static Texture2D GetOpticVignetteTexture()
        {
            if (_opticVignetteTex != null) return _opticVignetteTex;
            int sz = 256;
            _opticVignetteTex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            _opticVignetteTex.wrapMode = TextureWrapMode.Clamp;
            _opticVignetteTex.filterMode = FilterMode.Bilinear;
            Color32[] px = new Color32[sz * sz];
            float inv = 1f / (sz - 1);
            for (int y = 0; y < sz; y++)
            {
                float ny = (y * inv) * 2f - 1f;
                for (int x = 0; x < sz; x++)
                {
                    float nx = (x * inv) * 2f - 1f;
                    // Slightly wider ellipse matching authentic 16:9-cropped Sosna-U tube sight in zoom-out!
                    float r = Mathf.Sqrt(nx * nx * 0.88f + ny * ny * 1.00f);
                    float a = Mathf.Clamp01((r - 0.80f) / 0.28f);
                    a = a * a * (3f - 2f * a);
                    px[y * sz + x] = new Color32(0, 0, 0, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            _opticVignetteTex.SetPixels32(px);
            _opticVignetteTex.Apply(false, true);
            _opticVignetteTex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return _opticVignetteTex;
        }

        public static Mesh GetPrimitiveMesh(PrimitiveType type)
        {
            if (type == PrimitiveType.Cube && _unitCubeMesh != null) return _unitCubeMesh;
            if (type == PrimitiveType.Cylinder && _unitCylMesh != null) return _unitCylMesh;
            GameObject tmp = GameObject.CreatePrimitive(type);
            MeshFilter mf = tmp.GetComponent<MeshFilter>();
            Mesh m = (mf != null) ? mf.sharedMesh : null;
            UnityEngine.Object.DestroyImmediate(tmp);
            if (type == PrimitiveType.Cube) _unitCubeMesh = m;
            else if (type == PrimitiveType.Cylinder) _unitCylMesh = m;
            return m;
        }

        public static Material GetXrayModuleMaterial(string key, Color color)
        {
            Material mat;
            if (_xrayModuleMats.TryGetValue(key, out mat) && mat != null && mat.shader != null) return mat;

            Shader sh = Shader.Find("Standard");
            if (sh == null) sh = _templateShader;
            if (sh == null) return null;

            mat = new Material(sh);
            mat.name = "T14_XrayMod_" + key;
            mat.hideFlags = HideFlags.DontUnloadUnusedAsset;
            // Toned-down matte colors so X-Ray modules stay crisp and legible without glaring (v1.4.6)
            mat.SetColor("_Color", color * 0.72f);
            mat.SetFloat("_Metallic", 0.12f);
            mat.SetFloat("_Glossiness", 0.28f);
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 0.14f);
            }
            _xrayModuleMats[key] = mat;
            return mat;
        }

        public static Material GetXrayGhostMaterial()
        {
            if (_xrayGhostMat != null && _xrayGhostMat.shader != null) return _xrayGhostMat;
            try
            {
                Shader sh = Shader.Find("Standard");
                if (sh == null) sh = _templateShader;
                if (sh == null) return null;

                Material mat = new Material(sh);
                mat.name = "T14_XrayGhostGlass";
                mat.hideFlags = HideFlags.DontUnloadUnusedAsset;

                mat.SetFloat("_Mode", 2f); // Fade
                mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
                mat.SetColor("_Color", new Color(0.50f, 0.58f, 0.65f, 0.16f));
                mat.SetFloat("_Metallic", 0.1f);
                mat.SetFloat("_Glossiness", 0.35f);

                _xrayGhostMat = mat;
                return _xrayGhostMat;
            }
            catch
            {
                return null;
            }
        }

        public static Material GetMonochromeThermalMaterial()
        {
            if (_bwThermalMat != null && _bwThermalMat.shader != null)
            {
                return _bwThermalMat;
            }

            try
            {
                Material defMat = (FLIRCamera.Instance != null) ? FLIRCamera.Instance.DefaultBlitMaterial : null;
                if (defMat == null) return null;

                // Clone GHPC's native FLIR blit material directly (preserving exact native terrain/ambient lighting & keywords!)
                // NEVER force _TONEMAP or sRGB ramp (which crushes dark terrain to pitch-black!).
                Material mat = new Material(defMat);
                mat.name = "T14_FLIR_Monochrome_BW";
                mat.hideFlags = HideFlags.DontUnloadUnusedAsset;

                if (_bwColorRamp == null)
                {
                    // CRITICAL: linear = true so Unity Linear color space does NOT apply gamma-2.2 crush to terrain pixels!
                    _bwColorRamp = new Texture2D(256, 4, TextureFormat.RGBA32, false, true);
                    _bwColorRamp.name = "T14_BW_LinearColorRamp";
                    _bwColorRamp.wrapMode = TextureWrapMode.Clamp;
                    _bwColorRamp.filterMode = FilterMode.Bilinear;
                    _bwColorRamp.hideFlags = HideFlags.DontUnloadUnusedAsset;

                    float boost = Mathf.Clamp01(T14Config.ThermalTerrainBoost.Value);
                    Color32[] pixels = new Color32[256 * 4];
                    for (int x = 0; x < 256; x++)
                    {
                        float t = x / 255f;
                        // Blend pure linear identity with gently lifted low/mid curve so hills, trees, roads, and berms
                        // remain crystal-clear while hot vehicles still pop at full contrast!
                        float lifted = Mathf.Pow(t, 0.78f);
                        float v = Mathf.Clamp01(Mathf.Lerp(t, lifted, boost));
                        byte b = (byte)Mathf.RoundToInt(v * 255f);
                        Color32 c = new Color32(b, b, b, 255);
                        for (int y = 0; y < 4; y++) pixels[y * 256 + x] = c;
                    }
                    _bwColorRamp.SetPixels32(pixels);
                    _bwColorRamp.Apply(false, true);
                }

                if (mat.HasProperty("_ColorRamp")) mat.SetTexture("_ColorRamp", _bwColorRamp);
                if (mat.HasProperty("_UseColorRamp")) mat.SetInt("_UseColorRamp", 1);
                mat.EnableKeyword("_USE_COLOR_RAMP");

                _bwThermalMat = mat;
                MelonLogger.Msg("[T14Armata] Created linear-space monochrome B&W FLIR material (clear terrain + hot targets, boost=" + T14Config.ThermalTerrainBoost.Value.ToString("F2") + ").");
                return _bwThermalMat;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata] Failed to create monochrome FLIR material: " + ex.Message);
                return null;
            }
        }

        public static bool EnsureLoaded(GameObject donorRoot)
        {
            CaptureDonorTemplate(donorRoot);

            if (_loaded && _hullMesh != null && _turretMesh != null && _gunMesh != null)
            {
                return true;
            }

            if (string.IsNullOrEmpty(T14Mod.AssetDir) || !Directory.Exists(T14Mod.AssetDir))
            {
                MelonLogger.Error("[T14Armata] Missing Mods\\T14Armata asset folder!");
                return false;
            }

            try
            {
                for (int i = 0; i < 10; i++)
                {
                    if (_textures[i] != null) continue;
                    string texPath = Path.Combine(T14Mod.AssetDir, "tex_" + i + ".png");
                    if (!File.Exists(texPath)) continue;
                    byte[] bytes = File.ReadAllBytes(texPath);
                    Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                    tex.name = "T14_tex_" + i;
                    if (ImageConversion.LoadImage(tex, bytes, false))
                    {
                        tex.wrapMode = TextureWrapMode.Repeat;
                        tex.filterMode = FilterMode.Trilinear;
                        tex.anisoLevel = 4;
                        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                        _textures[i] = tex;
                    }
                }

                _hullMesh = LoadMeshFile(Path.Combine(T14Mod.AssetDir, "hull.t14mesh"), "T14_HullMesh", out _hullSpecs);
                _turretMesh = LoadMeshFile(Path.Combine(T14Mod.AssetDir, "turret.t14mesh"), "T14_TurretMesh", out _turretSpecs);
                _gunMesh = LoadMeshFile(Path.Combine(T14Mod.AssetDir, "gun.t14mesh"), "T14_GunMesh", out _gunSpecs);

                _loaded = (_hullMesh != null && _turretMesh != null && _gunMesh != null);
                MelonLogger.Msg("[T14Armata] Loaded custom 3D meshes & 10 PNG textures successfully.");
                return _loaded;
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[T14Armata] Failed to load T14 assets: " + ex);
                return false;
            }
        }

        private static void CaptureDonorTemplate(GameObject donorRoot)
        {
            if (_templateMat != null && _templateShader != null) return;
            if (donorRoot == null) return;

            MeshRenderer[] mrs = donorRoot.GetComponentsInChildren<MeshRenderer>(false);
            for (int i = 0; i < mrs.Length; i++)
            {
                MeshRenderer mr = mrs[i];
                if (mr == null || !mr.enabled) continue;
                Material m = mr.sharedMaterial;
                if (m == null || m.shader == null) continue;
                string sn = m.shader.name;
                if (sn.IndexOf("Particle", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (sn.IndexOf("UI", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (sn.IndexOf("Text", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (sn.IndexOf("Transparent", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (sn.IndexOf("Standard", StringComparison.OrdinalIgnoreCase) >= 0 || m.HasProperty("_MainTex"))
                {
                    _templateMat = m;
                    _templateShader = m.shader;
                    _donorVisualLayer = mr.gameObject.layer;
                    MelonLogger.Msg("[T14Armata] Captured donor template shader: " + sn + " (visualLayer=" + _donorVisualLayer + ")");
                    break;
                }
            }

            if (_templateShader == null)
            {
                _templateShader = Shader.Find("Standard (FLIR)");
                if (_templateShader == null) _templateShader = Shader.Find("Standard");
            }
        }

        public static T14HullSplitResult GetHullSplitParts()
        {
            Material[] allMats = BuildMaterials(_hullSpecs);
            if (!_hullSplitDone && _hullMesh != null && _hullSpecs != null && _hullSpecs.Length >= 8)
            {
                BuildCachedHullSplit(allMats);
            }

            T14HullSplitResult res = new T14HullSplitResult();
            res.StaticHullMesh = (_staticHullSplitMesh != null) ? _staticHullSplitMesh : _hullMesh;
            res.StaticHullMats = allMats;
            res.LeftTrackMesh = _leftTrackSplitMesh;
            res.RightTrackMesh = _rightTrackSplitMesh;
            if (allMats.Length > 7 && allMats[7] != null)
            {
                res.LeftTrackMat = new Material(allMats[7]);
                res.LeftTrackMat.name = "T14_TrackMat_L";
                res.RightTrackMat = new Material(allMats[7]);
                res.RightTrackMat.name = "T14_TrackMat_R";
            }
            for (int i = 0; i < _cachedWheelParts.Count; i++)
            {
                res.Wheels.Add(_cachedWheelParts[i]);
            }
            return res;
        }

        private static Mesh ExtractRemappedSubmesh(Vector3[] srcV, Vector3[] srcN, Vector2[] srcUv, List<int> tris, Vector3 pivot, string name)
        {
            Dictionary<int, int> remap = new Dictionary<int, int>(tris.Count);
            List<Vector3> outV = new List<Vector3>();
            List<Vector3> outN = new List<Vector3>();
            List<Vector2> outUv = new List<Vector2>();
            int[] outIdx = new int[tris.Count];

            for (int i = 0; i < tris.Count; i++)
            {
                int oldIdx = tris[i];
                int newIdx;
                if (!remap.TryGetValue(oldIdx, out newIdx))
                {
                    newIdx = outV.Count;
                    remap[oldIdx] = newIdx;
                    outV.Add(srcV[oldIdx] - pivot);
                    outN.Add(srcN[oldIdx]);
                    outUv.Add(srcUv[oldIdx]);
                }
                outIdx[i] = newIdx;
            }

            Mesh m = new Mesh();
            m.name = name;
            m.hideFlags = HideFlags.DontUnloadUnusedAsset;
            if (outV.Count > 65000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(outV);
            m.SetNormals(outN);
            m.SetUVs(0, outUv);
            m.SetTriangles(outIdx, 0);
            m.RecalculateBounds();
            return m;
        }

        private static void BuildCachedHullSplit(Material[] allMats)
        {
            _hullSplitDone = true;
            try
            {
                Vector3[] srcV = _hullMesh.vertices;
                Vector3[] srcN = _hullMesh.normals;
                Vector2[] srcUv = _hullMesh.uv;
                int subCount = _hullMesh.subMeshCount;
                if (srcV == null || srcV.Length == 0 || srcN == null || srcN.Length != srcV.Length || srcUv == null || srcUv.Length != srcV.Length)
                {
                    MelonLogger.Warning("[T14Armata] Hull mesh not CPU-readable; falling back to unsplit hull.");
                    _staticHullSplitMesh = _hullMesh;
                    return;
                }

                List<int>[] remainTris = new List<int>[subCount];
                for (int s = 0; s < subCount; s++)
                {
                    remainTris[s] = new List<int>();
                }

                List<int>[] wheelTris = new List<int>[WheelDefs.Length];
                for (int w = 0; w < WheelDefs.Length; w++) wheelTris[w] = new List<int>();

                // Split submesh 6 into 18 animated wheel meshes + remaining static suspension/chassis tris
                int[] sub6 = _hullMesh.GetTriangles(6);
                for (int i = 0; i < sub6.Length; i += 3)
                {
                    int i0 = sub6[i], i1 = sub6[i + 1], i2 = sub6[i + 2];
                    Vector3 v0 = srcV[i0], v1 = srcV[i1], v2 = srcV[i2];
                    int hitWheel = -1;
                    for (int w = 0; w < WheelDefs.Length; w++)
                    {
                        WheelSplitDef wd = WheelDefs[w];
                        if (v0.x < wd.X0 || v0.x > wd.X1 || v1.x < wd.X0 || v1.x > wd.X1 || v2.x < wd.X0 || v2.x > wd.X1) continue;
                        float r2 = wd.MaxR * wd.MaxR;
                        float d0 = (v0.y - wd.CY) * (v0.y - wd.CY) + (v0.z - wd.CZ) * (v0.z - wd.CZ);
                        float d1 = (v1.y - wd.CY) * (v1.y - wd.CY) + (v1.z - wd.CZ) * (v1.z - wd.CZ);
                        float d2 = (v2.y - wd.CY) * (v2.y - wd.CY) + (v2.z - wd.CZ) * (v2.z - wd.CZ);
                        if (d0 <= r2 && d1 <= r2 && d2 <= r2) { hitWheel = w; break; }
                    }
                    if (hitWheel >= 0)
                    {
                        wheelTris[hitWheel].Add(i0);
                        wheelTris[hitWheel].Add(i1);
                        wheelTris[hitWheel].Add(i2);
                    }
                    else
                    {
                        remainTris[6].Add(i0);
                        remainTris[6].Add(i1);
                        remainTris[6].Add(i2);
                    }
                }

                // Split submesh 7 into Left/Right track meshes so even neutral-steer scrolls independently
                List<int> leftTrackTris = new List<int>();
                List<int> rightTrackTris = new List<int>();
                int[] sub7 = _hullMesh.GetTriangles(7);
                for (int i = 0; i < sub7.Length; i += 3)
                {
                    int i0 = sub7[i], i1 = sub7[i + 1], i2 = sub7[i + 2];
                    float cx = (srcV[i0].x + srcV[i1].x + srcV[i2].x) / 3f;
                    if (cx < 0f) { leftTrackTris.Add(i0); leftTrackTris.Add(i1); leftTrackTris.Add(i2); }
                    else { rightTrackTris.Add(i0); rightTrackTris.Add(i1); rightTrackTris.Add(i2); }
                }

                for (int s = 0; s < subCount; s++)
                {
                    if (s == 6 || s == 7) continue;
                    remainTris[s].AddRange(_hullMesh.GetTriangles(s));
                }

                Mesh staticHull = new Mesh();
                staticHull.name = "T14_HullStaticSplit";
                staticHull.hideFlags = HideFlags.DontUnloadUnusedAsset;
                staticHull.indexFormat = IndexFormat.UInt32;
                staticHull.vertices = srcV;
                staticHull.normals = srcN;
                staticHull.uv = srcUv;
                staticHull.subMeshCount = subCount;
                for (int s = 0; s < subCount; s++)
                {
                    staticHull.SetTriangles(remainTris[s], s);
                }
                staticHull.RecalculateBounds();
                _staticHullSplitMesh = staticHull;

                _leftTrackSplitMesh = ExtractRemappedSubmesh(srcV, srcN, srcUv, leftTrackTris, Vector3.zero, "T14_TrackMesh_L");
                _rightTrackSplitMesh = ExtractRemappedSubmesh(srcV, srcN, srcUv, rightTrackTris, Vector3.zero, "T14_TrackMesh_R");

                _cachedWheelParts.Clear();
                Material wheelMat = (allMats.Length > 6) ? allMats[6] : null;
                for (int w = 0; w < WheelDefs.Length; w++)
                {
                    if (wheelTris[w].Count == 0) continue;
                    WheelSplitDef wd = WheelDefs[w];
                    Vector3 pivot = new Vector3(0.5f * (wd.X0 + wd.X1), wd.CY, wd.CZ);
                    T14WheelMeshPart wp = new T14WheelMeshPart();
                    wp.Name = wd.Name;
                    wp.IsRight = wd.IsRight;
                    wp.PivotLocal = pivot;
                    wp.SpinRadius = wd.SpinR;
                    wp.Mesh = ExtractRemappedSubmesh(srcV, srcN, srcUv, wheelTris[w], pivot, wd.Name + "_Mesh");
                    wp.Material = wheelMat;
                    _cachedWheelParts.Add(wp);
                }

                MelonLogger.Msg("[T14Armata] Split hull running gear: " + _cachedWheelParts.Count + " spinning wheels/idlers/sprockets + 2 independent scrolling tracks.");
                if (_cachedWheelParts.Count == 0)
                {
                    MelonLogger.Warning("[T14Armata] 0 wheels matched; falling back to unsplit hull.");
                    _staticHullSplitMesh = _hullMesh;
                    _leftTrackSplitMesh = null;
                    _rightTrackSplitMesh = null;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata] Wheel/track split fallback to static hull: " + ex.Message);
            }
        }

        public static T14LoadedPart GetHullPart()
        {
            T14LoadedPart p = new T14LoadedPart();
            p.Mesh = _hullMesh;
            p.Materials = BuildMaterials(_hullSpecs);
            return p;
        }

        public static void GetTurretSplitParts(Vector3 rwsPivotLocal, Vector3 rwsGunPivotInRig, out T14LoadedPart staticTurret, out T14LoadedPart crwsPod, out T14LoadedPart crwsGun)
        {
            Material[] allMats = BuildMaterials(_turretSpecs);
            if (!_turretSplitDone && _turretMesh != null && _turretSpecs != null && _turretSpecs.Length >= 3)
            {
                BuildCachedTurretSplit(rwsPivotLocal, rwsGunPivotInRig);
            }

            staticTurret = new T14LoadedPart();
            staticTurret.Mesh = (_staticTurretSplitMesh != null) ? _staticTurretSplitMesh : _turretMesh;
            staticTurret.Materials = allMats;

            if (_crwsSplitMesh != null && _crwsSplitMesh.vertexCount > 0)
            {
                crwsPod = new T14LoadedPart();
                crwsPod.Mesh = _crwsSplitMesh;
                crwsPod.Materials = allMats;
            }
            else
            {
                crwsPod = null;
            }

            if (_crwsGunSplitMesh != null && _crwsGunSplitMesh.vertexCount > 0)
            {
                crwsGun = new T14LoadedPart();
                crwsGun.Mesh = _crwsGunSplitMesh;
                crwsGun.Materials = allMats;
            }
            else
            {
                crwsGun = null;
            }
        }

        private static void BuildCachedTurretSplit(Vector3 rwsPivotLocal, Vector3 rwsGunPivotInRig)
        {
            _turretSplitDone = true;
            try
            {
                Vector3[] srcV = _turretMesh.vertices;
                Vector3[] srcN = _turretMesh.normals;
                Vector2[] srcUv = _turretMesh.uv;
                int subCount = _turretMesh.subMeshCount;
                if (srcV == null || srcV.Length == 0 || srcN == null || srcN.Length != srcV.Length || srcUv == null || srcUv.Length != srcV.Length)
                {
                    MelonLogger.Warning("[T14Armata] Turret mesh not CPU-readable; CRWS stays static.");
                    _staticTurretSplitMesh = _turretMesh;
                    return;
                }

                List<int>[] remainTris = new List<int>[subCount];
                List<int>[] crwsTris = new List<int>[subCount];
                List<bool>[] crwsUnrot = new List<bool>[subCount];
                int totalCrwsTris = 0;

                // Gather candidate CRWS triangles (sub0 glass + sub2 pod/mount/barrel) across both submeshes
                List<int> candSub = new List<int>();
                List<int> candI0 = new List<int>();
                List<int> candI1 = new List<int>();
                List<int> candI2 = new List<int>();

                for (int s = 0; s < subCount; s++)
                {
                    remainTris[s] = new List<int>();
                    crwsTris[s] = new List<int>();
                    crwsUnrot[s] = new List<bool>();
                    int[] inds = _turretMesh.GetTriangles(s);
                    if (s == 0 || s == 2)
                    {
                        for (int i = 0; i < inds.Length; i += 3)
                        {
                            int i0 = inds[i], i1 = inds[i + 1], i2 = inds[i + 2];
                            Vector3 v0 = srcV[i0], v1 = srcV[i1], v2 = srcV[i2];
                            // Exact CRWS pod + optic glass + 12.7mm Kord barrel box (0 antennas/roof caught!)
                            bool inCrws =
                                v0.x >= -0.03f && v0.x <= 0.76f && v0.y >= 1.09f && v0.y <= 1.59f && v0.z >= -1.82f && v0.z <= -0.93f &&
                                v1.x >= -0.03f && v1.x <= 0.76f && v1.y >= 1.09f && v1.y <= 1.59f && v1.z >= -1.82f && v1.z <= -0.93f &&
                                v2.x >= -0.03f && v2.x <= 0.76f && v2.y >= 1.09f && v2.y <= 1.59f && v2.z >= -1.82f && v2.z <= -0.93f;
                            if (inCrws)
                            {
                                candSub.Add(s); candI0.Add(i0); candI1.Add(i1); candI2.Add(i2);
                            }
                            else
                            {
                                remainTris[s].Add(i0); remainTris[s].Add(i1); remainTris[s].Add(i2);
                            }
                        }
                    }
                    else
                    {
                        remainTris[s].AddRange(inds);
                    }
                }

                // Connected-component classification:
                // - Flat roof flange (maxY <= 1.095) stays static at 0 deg.
                // - CITV drum (sub0 glass OR maxR <= 0.235 & avgY >= 1.26) rotates with CRWS at 0 deg offset.
                // - 12.7mm Kord gun mount/barrel/rear box (posed -21.62 deg in Sketchfab mesh!) is un-skewed +21.62 deg around (0.395, -1.152).
                int nCand = candSub.Count;
                if (nCand == 0)
                {
                    _staticTurretSplitMesh = _turretMesh;
                    return;
                }

                int[] uf = new int[nCand];
                for (int i = 0; i < nCand; i++) uf[i] = i;
                Dictionary<string, int> vOwner = new Dictionary<string, int>(nCand * 2);
                for (int i = 0; i < nCand; i++)
                {
                    int[] idxs = new int[] { candI0[i], candI1[i], candI2[i] };
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 v = srcV[idxs[k]];
                        string vk = Mathf.RoundToInt(v.x * 1000f) + "," + Mathf.RoundToInt(v.y * 1000f) + "," + Mathf.RoundToInt(v.z * 1000f);
                        int other;
                        if (vOwner.TryGetValue(vk, out other))
                        {
                            int ra = i; while (uf[ra] != ra) ra = uf[ra];
                            int rb = other; while (uf[rb] != rb) rb = uf[rb];
                            if (ra != rb) uf[ra] = rb;
                        }
                        else
                        {
                            vOwner[vk] = i;
                        }
                    }
                }

                Dictionary<int, float> cMaxY = new Dictionary<int, float>();
                Dictionary<int, float> cSumY = new Dictionary<int, float>();
                Dictionary<int, int> cCnt = new Dictionary<int, int>();
                Dictionary<int, float> cMaxR = new Dictionary<int, float>();
                Dictionary<int, bool> cHasS0 = new Dictionary<int, bool>();
                for (int i = 0; i < nCand; i++)
                {
                    int r = i; while (uf[r] != r) { uf[r] = uf[uf[r]]; r = uf[r]; }
                    Vector3[] triV = new Vector3[] { srcV[candI0[i]], srcV[candI1[i]], srcV[candI2[i]] };
                    if (!cCnt.ContainsKey(r)) { cMaxY[r] = -999f; cSumY[r] = 0f; cCnt[r] = 0; cMaxR[r] = 0f; cHasS0[r] = false; }
                    if (candSub[i] == 0) cHasS0[r] = true;
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 v = triV[k];
                        if (v.y > cMaxY[r]) cMaxY[r] = v.y;
                        cSumY[r] += v.y;
                        cCnt[r]++;
                        float dx = v.x - rwsPivotLocal.x;
                        float dz = v.z - rwsPivotLocal.z;
                        float rad = Mathf.Sqrt(dx * dx + dz * dz);
                        if (rad > cMaxR[r]) cMaxR[r] = rad;
                    }
                }

                // Straighten the -21.62 deg pre-posed Kord mount/barrel around CITV axis (0.395, -1.152),
                // then split the 9 elevating 12.7mm Kord gun components (straightened maxX <= 0.21, minY >= 1.35) around the real #6 trunnion pin!
                float unrotRad = 21.62f * Mathf.Deg2Rad;
                float uCos = Mathf.Cos(unrotRad);
                float uSin = Mathf.Sin(unrotRad);

                Dictionary<int, float> cMaxXStr = new Dictionary<int, float>();
                Dictionary<int, float> cMinYStr = new Dictionary<int, float>();
                for (int i = 0; i < nCand; i++)
                {
                    int r = i; while (uf[r] != r) r = uf[r];
                    if (!cMaxXStr.ContainsKey(r)) { cMaxXStr[r] = -999f; cMinYStr[r] = 999f; }
                    Vector3[] triV = new Vector3[] { srcV[candI0[i]], srcV[candI1[i]], srcV[candI2[i]] };
                    for (int k = 0; k < 3; k++)
                    {
                        float dx = triV[k].x - rwsPivotLocal.x;
                        float dz = triV[k].z - rwsPivotLocal.z;
                        float sx = rwsPivotLocal.x + dx * uCos + dz * uSin;
                        if (sx > cMaxXStr[r]) cMaxXStr[r] = sx;
                        if (triV[k].y < cMinYStr[r]) cMinYStr[r] = triV[k].y;
                    }
                }

                List<int>[] gunTris = new List<int>[subCount];
                for (int s = 0; s < subCount; s++) gunTris[s] = new List<int>();
                int unrotTris = 0;
                int gunPitchTris = 0;
                for (int i = 0; i < nCand; i++)
                {
                    int r = i; while (uf[r] != r) r = uf[r];
                    int s = candSub[i];
                    if (cMaxY[r] <= 1.095f)
                    {
                        remainTris[s].Add(candI0[i]); remainTris[s].Add(candI1[i]); remainTris[s].Add(candI2[i]);
                    }
                    else
                    {
                        float avgY = cSumY[r] / cCnt[r];
                        bool isCitv = cHasS0[r] || (cMaxR[r] <= 0.235f && avgY >= 1.26f);
                        bool doUnrot = !isCitv;
                        bool isGunPitch = doUnrot && cMaxXStr[r] <= 0.21f && cMinYStr[r] >= 1.35f;
                        if (doUnrot) unrotTris++;
                        if (isGunPitch)
                        {
                            gunTris[s].Add(candI0[i]); gunTris[s].Add(candI1[i]); gunTris[s].Add(candI2[i]);
                            gunPitchTris++;
                        }
                        else
                        {
                            crwsTris[s].Add(candI0[i]); crwsTris[s].Add(candI1[i]); crwsTris[s].Add(candI2[i]);
                            crwsUnrot[s].Add(doUnrot);
                        }
                        totalCrwsTris++;
                    }
                }

                if (totalCrwsTris == 0)
                {
                    _staticTurretSplitMesh = _turretMesh;
                    return;
                }

                Mesh staticTurret = new Mesh();
                staticTurret.name = "T14_TurretStaticSplit";
                staticTurret.hideFlags = HideFlags.DontUnloadUnusedAsset;
                staticTurret.indexFormat = IndexFormat.UInt32;
                staticTurret.vertices = srcV;
                staticTurret.normals = srcN;
                staticTurret.uv = srcUv;
                staticTurret.subMeshCount = subCount;
                for (int s = 0; s < subCount; s++) staticTurret.SetTriangles(remainTris[s], s);
                staticTurret.RecalculateBounds();
                _staticTurretSplitMesh = staticTurret;

                // Build yaw-only CRWS body + CITV mesh (relative to rwsPivotLocal)
                Dictionary<long, int> remap = new Dictionary<long, int>();
                List<Vector3> outV = new List<Vector3>();
                List<Vector3> outN = new List<Vector3>();
                List<Vector2> outUv = new List<Vector2>();
                List<int>[] outSub = new List<int>[subCount];
                for (int s = 0; s < subCount; s++)
                {
                    outSub[s] = new List<int>(crwsTris[s].Count);
                    for (int i = 0; i < crwsTris[s].Count; i++)
                    {
                        int oldIdx = crwsTris[s][i];
                        bool doUnrot = crwsUnrot[s][i / 3];
                        long rk = ((long)oldIdx << 1) | (doUnrot ? 1L : 0L);
                        int newIdx;
                        if (!remap.TryGetValue(rk, out newIdx))
                        {
                            newIdx = outV.Count;
                            remap[rk] = newIdx;
                            Vector3 pv = srcV[oldIdx];
                            Vector3 pn = srcN[oldIdx];
                            float dx = pv.x - rwsPivotLocal.x;
                            float dz = pv.z - rwsPivotLocal.z;
                            if (doUnrot)
                            {
                                float rx = dx * uCos + dz * uSin;
                                float rz = -dx * uSin + dz * uCos;
                                outV.Add(new Vector3(rx, pv.y - rwsPivotLocal.y, rz));
                                float rnx = pn.x * uCos + pn.z * uSin;
                                float rnz = -pn.x * uSin + pn.z * uCos;
                                outN.Add(new Vector3(rnx, pn.y, rnz).normalized);
                            }
                            else
                            {
                                outV.Add(new Vector3(dx, pv.y - rwsPivotLocal.y, dz));
                                outN.Add(pn);
                            }
                            outUv.Add(srcUv[oldIdx]);
                        }
                        outSub[s].Add(newIdx);
                    }
                }
                Mesh crws = new Mesh();
                crws.name = "T14_CRWS_SplitMesh";
                crws.hideFlags = HideFlags.DontUnloadUnusedAsset;
                crws.indexFormat = IndexFormat.UInt32;
                crws.SetVertices(outV);
                crws.SetNormals(outN);
                crws.SetUVs(0, outUv);
                crws.subMeshCount = subCount;
                for (int s = 0; s < subCount; s++) crws.SetTriangles(outSub[s], s);
                crws.RecalculateBounds();
                _crwsSplitMesh = crws;

                // Build elevating 12.7mm Kord gun mesh (un-skewed +21.62 deg, shifted relative to real #6 trunnion pin!)
                if (gunPitchTris > 0)
                {
                    Dictionary<int, int> gRemap = new Dictionary<int, int>();
                    List<Vector3> gV = new List<Vector3>();
                    List<Vector3> gN = new List<Vector3>();
                    List<Vector2> gUv = new List<Vector2>();
                    List<int>[] gSub = new List<int>[subCount];
                    for (int s = 0; s < subCount; s++)
                    {
                        gSub[s] = new List<int>(gunTris[s].Count);
                        for (int i = 0; i < gunTris[s].Count; i++)
                        {
                            int oldIdx = gunTris[s][i];
                            int newIdx;
                            if (!gRemap.TryGetValue(oldIdx, out newIdx))
                            {
                                newIdx = gV.Count;
                                gRemap[oldIdx] = newIdx;
                                Vector3 pv = srcV[oldIdx];
                                Vector3 pn = srcN[oldIdx];
                                float dx = pv.x - rwsPivotLocal.x;
                                float dz = pv.z - rwsPivotLocal.z;
                                float rx = dx * uCos + dz * uSin;
                                float rz = -dx * uSin + dz * uCos;
                                gV.Add(new Vector3(
                                    rx - rwsGunPivotInRig.x,
                                    (pv.y - rwsPivotLocal.y) - rwsGunPivotInRig.y,
                                    rz - rwsGunPivotInRig.z));
                                float rnx = pn.x * uCos + pn.z * uSin;
                                float rnz = -pn.x * uSin + pn.z * uCos;
                                gN.Add(new Vector3(rnx, pn.y, rnz).normalized);
                                gUv.Add(srcUv[oldIdx]);
                            }
                            gSub[s].Add(newIdx);
                        }
                    }
                    Mesh gMesh = new Mesh();
                    gMesh.name = "T14_CRWS_GunSplitMesh";
                    gMesh.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    gMesh.indexFormat = IndexFormat.UInt32;
                    gMesh.SetVertices(gV);
                    gMesh.SetNormals(gN);
                    gMesh.SetUVs(0, gUv);
                    gMesh.subMeshCount = subCount;
                    for (int s = 0; s < subCount; s++) gMesh.SetTriangles(gSub[s], s);
                    gMesh.RecalculateBounds();
                    _crwsGunSplitMesh = gMesh;
                }

                MelonLogger.Msg("[T14Armata] Split CRWS 3D model: yaw=" + (totalCrwsTris - gunPitchTris) + " tris + gunPitch=" + gunPitchTris + " tris (un-skewed " + unrotTris + " tris +21.62 deg) pivot=" + rwsPivotLocal + " gunPin=" + (rwsPivotLocal + rwsGunPivotInRig));
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata] CRWS split fallback: " + ex.Message);
                _staticTurretSplitMesh = _turretMesh;
            }
        }

        public static T14LoadedPart GetTurretPart()
        {
            T14LoadedPart p = new T14LoadedPart();
            p.Mesh = _turretMesh;
            p.Materials = BuildMaterials(_turretSpecs);
            return p;
        }

        public static T14LoadedPart GetGunPart()
        {
            T14LoadedPart p = new T14LoadedPart();
            p.Mesh = _gunMesh;
            p.Materials = BuildMaterials(_gunSpecs);
            return p;
        }

        private static Material[] BuildMaterials(T14SubmeshSpec[] specs)
        {
            if (specs == null) return new Material[0];
            Material[] mats = new Material[specs.Length];
            for (int i = 0; i < specs.Length; i++)
            {
                T14SubmeshSpec s = specs[i];
                string key = s.TexIndex + "_" + Mathf.RoundToInt(s.Color.r * 100) + "_" +
                             Mathf.RoundToInt(s.Color.g * 100) + "_" + Mathf.RoundToInt(s.Color.b * 100);
                Material mat;
                if (!_matCache.TryGetValue(key, out mat) || mat == null || mat.shader == null)
                {
                    Shader sh = _templateShader != null ? _templateShader : Shader.Find("Standard");
                    mat = _templateMat != null ? new Material(_templateMat) : new Material(sh);
                    mat.name = "T14_Mat_" + key;
                    mat.hideFlags = HideFlags.DontUnloadUnusedAsset;

                    if (mat.HasProperty("_BumpMap")) mat.SetTexture("_BumpMap", null);
                    if (mat.HasProperty("_MetallicGlossMap")) mat.SetTexture("_MetallicGlossMap", null);
                    if (mat.HasProperty("_OcclusionMap")) mat.SetTexture("_OcclusionMap", null);
                    if (mat.HasProperty("_DetailAlbedoMap")) mat.SetTexture("_DetailAlbedoMap", null);
                    if (mat.HasProperty("_DetailNormalMap")) mat.SetTexture("_DetailNormalMap", null);
                    if (mat.HasProperty("_EmissionMap")) mat.SetTexture("_EmissionMap", null);
                    mat.DisableKeyword("_NORMALMAP");
                    mat.DisableKeyword("_METALLICGLOSSMAP");
                    mat.DisableKeyword("_DETAIL_MULX2");
                    mat.DisableKeyword("_EMISSION");

                    Texture2D tex = (s.TexIndex >= 0 && s.TexIndex < _textures.Length) ? _textures[s.TexIndex] : null;
                    if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
                    if (mat.HasProperty("_Color")) mat.SetColor("_Color", s.Color);
                    if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", s.Metallic);
                    if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", s.Smoothness);

                    // Tracks (tex_7.png): enable alpha-cutout transparency so gaps between links show roadwheels cleanly (zero white/blue bleed!)
                    if (s.TexIndex == 7)
                    {
                        if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 1f);
                        if (mat.HasProperty("_Cutoff")) mat.SetFloat("_Cutoff", 0.45f);
                        if (mat.HasProperty("_SrcBlend")) mat.SetInt("_SrcBlend", (int)BlendMode.One);
                        if (mat.HasProperty("_DstBlend")) mat.SetInt("_DstBlend", (int)BlendMode.Zero);
                        if (mat.HasProperty("_ZWrite")) mat.SetInt("_ZWrite", 1);
                        mat.EnableKeyword("_ALPHATEST_ON");
                        mat.DisableKeyword("_ALPHABLEND_ON");
                        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                        mat.SetOverrideTag("RenderType", "TransparentCutout");
                        mat.renderQueue = 2450;
                    }

                    _matCache[key] = mat;
                }
                mats[i] = mat;
            }
            return mats;
        }

        private static Mesh LoadMeshFile(string path, string meshName, out T14SubmeshSpec[] specs)
        {
            specs = null;
            if (!File.Exists(path))
            {
                MelonLogger.Error("[T14Armata] Missing mesh file: " + path);
                return null;
            }

            List<Vector3> allVerts = new List<Vector3>();
            List<Vector3> allNorms = new List<Vector3>();
            List<Vector2> allUvs = new List<Vector2>();
            List<int[]> subIndices = new List<int[]>();

            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (BinaryReader br = new BinaryReader(fs))
            {
                byte[] magic = br.ReadBytes(4);
                if (magic.Length != 4 || Encoding.ASCII.GetString(magic) != "T14M")
                {
                    MelonLogger.Error("[T14Armata] Invalid mesh header in " + path);
                    return null;
                }
                int version = br.ReadInt32();
                int subCount = br.ReadInt32();
                specs = new T14SubmeshSpec[subCount];

                for (int s = 0; s < subCount; s++)
                {
                    T14SubmeshSpec spec = new T14SubmeshSpec();
                    spec.TexIndex = br.ReadInt32();
                    float r = br.ReadSingle();
                    float g = br.ReadSingle();
                    float b = br.ReadSingle();
                    float a = br.ReadSingle();
                    spec.Color = new Color(r, g, b, a);
                    spec.Metallic = br.ReadSingle();
                    spec.Smoothness = br.ReadSingle();
                    specs[s] = spec;

                    int vCount = br.ReadInt32();
                    int baseVertex = allVerts.Count;

                    for (int i = 0; i < vCount; i++)
                    {
                        float x = br.ReadSingle();
                        float y = br.ReadSingle();
                        float z = br.ReadSingle();
                        allVerts.Add(new Vector3(x, y, z));
                    }
                    for (int i = 0; i < vCount; i++)
                    {
                        float nx = br.ReadSingle();
                        float ny = br.ReadSingle();
                        float nz = br.ReadSingle();
                        allNorms.Add(new Vector3(nx, ny, nz));
                    }
                    for (int i = 0; i < vCount; i++)
                    {
                        float u = br.ReadSingle();
                        float v = br.ReadSingle();
                        allUvs.Add(new Vector2(u, v));
                    }

                    int iCount = br.ReadInt32();
                    int[] inds = new int[iCount];
                    for (int i = 0; i < iCount; i++)
                    {
                        inds[i] = baseVertex + br.ReadInt32();
                    }
                    subIndices.Add(inds);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = meshName;
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(allVerts);
            mesh.SetNormals(allNorms);
            mesh.SetUVs(0, allUvs);
            mesh.subMeshCount = subIndices.Count;
            for (int s = 0; s < subIndices.Count; s++)
            {
                mesh.SetTriangles(subIndices[s], s, false);
            }
            mesh.RecalculateBounds();
            // Keep hull & turret meshes CPU-readable so BuildCachedHullSplit() and BuildCachedTurretSplit() can split wheels, tracks & CRWS!
            bool makeNoLongerReadable = !string.Equals(meshName, "T14_HullMesh", StringComparison.Ordinal) &&
                                        !string.Equals(meshName, "T14_TurretMesh", StringComparison.Ordinal);
            mesh.UploadMeshData(makeNoLongerReadable);
            mesh.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return mesh;
        }
    }

    public class T14ArmataController : MonoBehaviour
    {
        // Extracted geometric constants in Unity meters (at base scale 0.00094)
        private const float TURRET_RING_Y = 1.4767f;
        private const float GUN_LOCAL_Y = 0.5029f;
        private const float GUN_LOCAL_Z = 0.8719f;
        private const float MUZZLE_LOCAL_Z = 5.3712f;
        private static readonly Vector3 COAX_MUZZLE_LOCAL = new Vector3(0.24f, 0.02f, 0.80f);
        private static readonly Vector3 RWS_RIG_LOCAL = new Vector3(0.395f, 1.42f, -1.152f);
        private static readonly Vector3 RWS_GUN_PIVOT_IN_RIG = new Vector3(-0.2825f, 0.0685f, -0.344f);
        private static readonly Vector3 RWS_OPTIC_IN_RIG = new Vector3(0.00f, -0.01f, 0.18f);
        private static readonly Vector3 RWS_MUZZLE_IN_RIG = new Vector3(-0.2825f, 0.0685f, 0.294f);
        private static readonly Vector3 RWS_MUZZLE_LOCAL = new Vector3(0.1125f, 1.4885f, -0.858f);

        private static readonly FieldInfo UniformArmorTypeField = AccessTools.Field(typeof(UniformArmor), "_armorType");
        private static readonly FieldInfo UniformArmorIsEraField = AccessTools.Field(typeof(UniformArmor), "_isEra");
        private static readonly FieldInfo UniformArmorIsSlatField = AccessTools.Field(typeof(UniformArmor), "_isSlatArmor");
        private static readonly FieldInfo UniformArmorUnitField = AccessTools.Field(typeof(UniformArmor), "<Unit>k__BackingField");
        private static readonly FieldInfo SimpleNightVisionPostField = AccessTools.Field(typeof(SimpleNightVision), "_postVolume");
        private static readonly FieldInfo CameraSlotPolarityField = AccessTools.Field(typeof(CameraSlot), "_flirPolarity");
        private static readonly FieldInfo LateFollowParentUnitField = AccessTools.Field(typeof(LateFollow), "_parentUnit");
        private static readonly FieldInfo AarVisualRenderersField = AccessTools.Field(typeof(AarVisual), "_renderers");
        private static readonly FieldInfo UnitDesignatedSlotsField = AccessTools.Field(typeof(Unit), "_designatedCameraSlots");
        private static readonly FieldInfo CameraSlotUsableWeaponField = AccessTools.Field(typeof(CameraSlot), "_isUsableByWeapon");
        private static readonly FieldInfo CameraSlotUsableDamageField = AccessTools.Field(typeof(CameraSlot), "_isUsableByDamage");
        private static readonly FieldInfo NwhMaxFwdSpeedField = AccessTools.Field(typeof(NwhChassis), "_maxForwardSpeed");
        private static readonly FieldInfo NwhMaxRevSpeedField = AccessTools.Field(typeof(NwhChassis), "_maxReverseSpeed");
        private static readonly FieldInfo AmmoRackClipTypesField = AccessTools.Field(typeof(GHPC.Weapons.AmmoRack), "_clipTypes");
        private static readonly FieldInfo AmmoRackInitialCountsField = AccessTools.Field(typeof(GHPC.Weapons.AmmoRack), "_initialClipCounts");
        private static readonly FieldInfo WeaponMuzzleField = AccessTools.Field(typeof(WeaponSystem), "_muzzleIdentity");
        private static readonly FieldInfo WeaponCodexField = AccessTools.Field(typeof(WeaponSystem), "CodexEntry");
        private static readonly MethodInfo CameraManagerRescanMethod = AccessTools.Method(typeof(CameraManager), "RescanCamSlots", new Type[] { typeof(CameraSlot[]) });
        private static readonly MethodInfo CameraManagerAttachSlotMethod = AccessTools.Method(typeof(CameraManager), "AttachCamToSlot", new Type[] { typeof(CameraSlot) });
        private static readonly MethodInfo CameraManagerUpdateExclMethod = AccessTools.Method(typeof(CameraManager), "UpdateWeaponExclusions", new Type[] { typeof(WeaponSystem) });
        private static readonly MethodInfo FcsSetRangeMethod = AccessTools.Method(typeof(FireControlSystem), "SetRange", new Type[] { typeof(float), typeof(bool) });
        private static readonly MethodInfo LiveRoundInitMethod = AccessTools.Method(typeof(LiveRound), "Init");
        private static bool _topdownRefreshedThisSession;

        internal Unit UnitComp;
        internal Transform TurretAnchor;
        internal Transform GunAnchor;
        internal WeaponSystem MainWeapon;
        internal WeaponSystem CoaxWeapon;
        internal WeaponSystem RoofWeapon;
        internal WeaponSystemInfo MainWeaponInfo;
        internal WeaponSystemInfo RwsWeaponInfo;
        internal FireControlSystem MainFcs;
        internal FireControlSystem RwsFcs;
        internal AimablePlatform RwsYawPlatform;
        internal AimablePlatform RwsPitchPlatform;
        internal CameraSlot GunnerDaySlot;
        internal CameraSlot GunnerThermalSlot;
        internal CameraSlot CommanderRwsSlot;
        internal AmmoType RwsAmmoType;

        // Digital Target Auto-Tracker + Size-Adaptive Target Outline + Hunter-Killer State
        internal Unit TrackedTarget;
        internal Unit HoveredTarget;
        internal bool HasHoveredTarget;
        internal Rect TargetOutlineRect;
        internal bool HasTargetOutlineRect;
        internal float TargetDistanceM;
        internal float TargetSpeedKmh;
        internal Vector2 LeadScreenPos;
        internal bool HasLeadScreenPos;

        internal bool HunterKillerActive;
        internal bool HunterKillerAligned;
        internal float HunterKillerAngleErr;
        internal float HunterKillerRangeM;
        internal Vector3 HunterKillerWorldPoint;
        internal Unit HunterKillerTargetUnit;
        private float _hkStartTime;
        private float _lastTrackRefreshTime;
        private Unit[] _cachedSceneUnits;
        private Vector3 _prevTargetPos;
        private Vector3 _smoothedTargetVel;
        private bool _hasPrevTargetPos;
        private float _targetOccludedTimer;
        private NwhChassis _nwhChassis;
        private float _lastRevShiftTime;

        private Transform _turretBone;
        private Transform _gunBone;
        private Transform _visualRoot;
        private Transform _hullAnchor;
        private GameObject _armorRigRoot;
        private Transform _armorHullHolder;
        private Transform _armorTurretHolder;
        private Transform _armorGunHolder;
        private Vector3 _turretInitFwdInBone;
        private Vector3 _gunInitFwdInBone;
        private Vector3 _turretStartLocalInRoot;
        private Quaternion _turretStartRotOffset;
        private bool _rigReady;
        private bool _lastXrayState;
        private readonly HashSet<int> _lastCrewAarIds = new HashSet<int>();
        private static readonly FieldInfo AimableUnitField = AccessTools.Field(typeof(AimablePlatform), "_unit");
        private static readonly FieldInfo AmmoRackVisualSlotsField = AccessTools.Field(typeof(GHPC.Weapons.AmmoRack), "VisualSlots");
        private static readonly FieldInfo AmmoRackChargeSlotsField = AccessTools.Field(typeof(GHPC.Weapons.AmmoRack), "ChargeSlots");
        private static readonly FieldInfo PlayerSmokeMgrField = AccessTools.Field(typeof(PlayerInput), "_smokeLauncherManager");
        private static readonly FieldInfo SmokeTriggerBlockField = AccessTools.Field(typeof(VehicleSmokeManager), "_triggerBlockTimer");
        private static readonly FieldInfo PlayerGunnerBrainField = AccessTools.Field(typeof(PlayerInput), "_gunnerBrain");
        private static readonly FieldInfo CameraSlotFovIndexField = AccessTools.Field(typeof(CameraSlot), "<FovIndex>k__BackingField");
        internal static T14ArmataController ActivePlayerT14;
        private CameraSlot _lastPlayerSlot;
        private int _rwsFeedFixAttempts;
        private static readonly FieldInfo FeedLockedClipField = AccessTools.Field(typeof(AmmoFeed), "_queuedClipTypeLockedIn");
        private static readonly FieldInfo FeedQueuedClipField = AccessTools.Field(typeof(AmmoFeed), "<QueuedClipType>k__BackingField");
        private static readonly MethodInfo FeedLoadedClipGetter = AccessTools.PropertyGetter(typeof(AmmoFeed), "LoadedClip");
        private static readonly MethodInfo FeedTryClipMethod = AccessTools.Method(typeof(AmmoFeed), "TryFinalFeedNewClip", new Type[] { typeof(int) });
        private static readonly MethodInfo FeedTryRoundMethod = AccessTools.Method(typeof(AmmoFeed), "TryFinalFeedNewRound", new Type[] { typeof(bool) });
        private class CachedUnitBounds
        {
            public Renderer[] Renderers;
            public Bounds WorldBounds;
            public float NextRendScanTime;
            public float NextBoundsTime;
        }
        private static readonly Dictionary<int, CachedUnitBounds> UnitBoundsCache = new Dictionary<int, CachedUnitBounds>();
        private static GameObject _cachedDonorSmokePrefab;
        private static string _cachedDonorSmokeSource;
        private static VehicleSmokeManager _cachedDonorSmokeVsm;
        private static AsyncOperationHandle<GameObject> _donorSmokeHandle;
        private static bool _hasDonorSmokeHandle;
        private Rigidbody _vehicleRb;
        private Vector3 _commanderHatchOffset = new Vector3(0.78f, 2.08f, 1.80f);
        private readonly Dictionary<AmmoType.AmmoClip, AmmoType.AmmoClip> _ammoClipUpgradeMap = new Dictionary<AmmoType.AmmoClip, AmmoType.AmmoClip>();
        private readonly Dictionary<AmmoType, AmmoType> _ammoTypeUpgradeMap = new Dictionary<AmmoType, AmmoType>();
        private AmmoClipCodexScriptable _primaryUpgradedClip;
        private readonly List<Transform> _wheelPivots = new List<Transform>();
        private readonly List<bool> _wheelIsRight = new List<bool>();
        private readonly List<float> _wheelSpinRadii = new List<float>();
        private readonly List<float> _wheelAnglesDeg = new List<float>();
        private Material _trackMatLeft;
        private Material _trackMatRight;
        private float _trackUvLeft;
        private float _trackUvRight;
        private Transform _crwsVisualTransform;
        private Transform _crwsGunVisualTransform;
        private VehicleSmokeManager _smokeManager;
        private float _nextFallbackSmokeTime;
        private Vector3 _balancedCoM;
        private bool _hasBalancedCoM;
        private readonly List<MeshRenderer> _t14Renderers = new List<MeshRenderer>();
        private readonly List<Material[]> _t14NormalMaterials = new List<Material[]>();
        private readonly List<Material[]> _t14GhostMaterials = new List<Material[]>();
        private readonly List<MeshRenderer> _t14XrayRenderers = new List<MeshRenderer>();
        private readonly List<Renderer> _hiddenDonorRenderers = new List<Renderer>();
        private readonly HashSet<int> _hiddenDonorIds = new HashSet<int>();
        private readonly HashSet<int> _hookedRackIds = new HashSet<int>();
        private readonly List<KeyValuePair<GHPC.Weapons.AmmoRack, Action>> _rackUnsubList = new List<KeyValuePair<GHPC.Weapons.AmmoRack, Action>>();
        private Transform _atgmAimProxy;

        internal struct ThreatEntry
        {
            public Unit TargetUnit;
            public bool IsInfantry;
            public bool IsGuidingAtgm;
            public bool IsLocked;
            public float DistM;
            public bool IsOnScreen;
            public Rect ScreenRect;
            public float RelBearingDeg;
        }
        internal readonly List<ThreatEntry> ActiveThreats = new List<ThreatEntry>();
        private float _nextThreatScanTime;

        // Fire-and-Forget IR Top-Attack ATGM state (Javelin-style, toggle with 'J'!)
        internal bool TopAttackModeEnabled = true;
        internal bool IsAtgmSelected;
        internal Unit TopAttackLockCandidate;
        internal bool HasTopAttackLockRect;
        internal Rect TopAttackLockRect;
        internal float TopAttackLockDistM;
        private bool _hookedMainFired;

        // Independent RWS 12.7mm Kord state (works in Commander/RWS TVD AND 3rd-person view!)
        internal int RwsAmmoRemaining;
        internal int RwsAmmoMax;
        internal float RwsLastLasedRange;
        internal bool IsRws3pActive;
        private bool _rwsSelectedFlag;
        private bool _loggedRws3pOnce;
        private float _rwsNextFireTime;
        private bool _rwsThermalEnabled;
        private bool _rwsBlackHot;
        private bool _rwsAudioPlaying;
        private bool _wasInCommanderRws;
        private bool _rwsAnglesInit;
        private float _rwsWorldYaw;
        private float _rwsPitch;
        private bool _turretParentedToBone;

        private void Awake()
        {
            UnitComp = GetComponent<Unit>();
            RwsAmmoMax = Mathf.Max(50, T14Config.RwsAmmoCapacity.Value);
            RwsAmmoRemaining = RwsAmmoMax;
            _rwsBlackHot = T14Config.ThermalDefaultBlackHot.Value;
        }

        private void OnDestroy()
        {
            StopRwsAudio();
            if (_hookedMainFired && MainWeapon != null)
            {
                try { MainWeapon.Fired -= OnMainWeaponFired; } catch { }
                _hookedMainFired = false;
            }
            for (int i = 0; i < _rackUnsubList.Count; i++)
            {
                try
                {
                    GHPC.Weapons.AmmoRack rk = _rackUnsubList[i].Key;
                    if (rk != null) rk.AmmoSetupChanged -= _rackUnsubList[i].Value;
                }
                catch { }
            }
            _rackUnsubList.Clear();
            if (ActivePlayerT14 == this)
            {
                ActivePlayerT14 = null;
                UnitBoundsCache.Clear();
            }
            if (_armorRigRoot != null)
            {
                UnityEngine.Object.Destroy(_armorRigRoot);
                _armorRigRoot = null;
            }
        }

        private void Start()
        {
            StartCoroutine(SetupRoutine());
        }

        private IEnumerator SetupRoutine()
        {
            BuildVisualRig();

            yield return null;
            yield return null;

            HideDonorRenderersAcrossAllRoots();

            SafeStep("Unmanned Turret, Crew Capsule, Armor & T-14 X-Ray Interior", SetupUnmannedTurretAndArmor);
            SafeStep("2A82-1M & 12.7mm Kord RWS (Coax Removed)", SetupWeaponsAndAmmo);
            SafeStep("Modern Digital FCS, High-Zoom B&W TVD & Commander RWS Sight", SetupOpticsAndFcs);
            SafeStep("1500hp X-12 Mobility", SetupMobility);
            SafeStep("Afghanit APS & T-90M-style TVD HUD", SetupAfghanitAndHud);
            SafeStep("48-rd Smoke Grenade Pods & Roof Mortars", SetupSmokeLaunchers);
            SafeStep("Refresh Bottom-Left X-Ray HUD Turret Snapshot", RefreshCombatOverhaulTopdownCacheOnce);

            yield return new WaitForSeconds(0.5f);
            HideDonorRenderersAcrossAllRoots();
            StripDonorInteriorAndAmmoVisuals(CollectAllVehicleRoots(), _lastCrewAarIds);
            LogRemainingDonorAarVisuals(CollectAllVehicleRoots(), _lastCrewAarIds);
            SyncMainFeedAndRacksToUpgradedAmmo();
            if (_hasBalancedCoM && _vehicleRb != null) _vehicleRb.centerOfMass = _balancedCoM;

            MelonLogger.Msg("[T14Armata] v1.8.7 fully initialized on " + gameObject.name);
        }

        private bool IsOurVisualNode(Transform t)
        {
            if (t == null) return false;
            if (_visualRoot != null && t.IsChildOf(_visualRoot)) return true;
            if (TurretAnchor != null && t.IsChildOf(TurretAnchor)) return true;
            if (GunAnchor != null && t.IsChildOf(GunAnchor)) return true;
            return false;
        }

        private void RefreshCombatOverhaulTopdownCacheOnce()
        {
            if (_topdownRefreshedThisSession) return;
            _topdownRefreshedThisSession = true;

            // Delete any premature disk cache written during frames 0-2 (before crew capsule relocation completed)
            T14Mod.CleanupStaleTopdownHudCache(true);

            // Safely invalidate GHPCCombatOverhaul's in-memory top-down silhouette cache (b.ba & B.Bv) if loaded
            try
            {
                Assembly[] loaded = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < loaded.Length; i++)
                {
                    Assembly a = loaded[i];
                    if (a == null) continue;
                    string an = a.GetName().Name;
                    if (!string.Equals(an, "GHPCCombatOverhaul", StringComparison.OrdinalIgnoreCase)) continue;

                    Type baType = a.GetType("b.ba");
                    if (baType != null)
                    {
                        MethodInfo resetM = baType.GetMethod("Reset", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                        if (resetM != null) resetM.Invoke(null, null);
                    }

                    Type bvType = a.GetType("B.Bv");
                    if (bvType != null)
                    {
                        FieldInfo dictF = bvType.GetField("aKx", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                        if (dictF != null)
                        {
                            IDictionary dict = dictF.GetValue(null) as IDictionary;
                            if (dict != null)
                            {
                                List<object> toRemove = new List<object>();
                                foreach (object key in dict.Keys)
                                {
                                    string ks = (key != null) ? key.ToString() : "";
                                    if (ks.IndexOf("T-14", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                        ks.IndexOf("T14", StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        toRemove.Add(key);
                                    }
                                }
                                for (int k = 0; k < toRemove.Count; k++) dict.Remove(toRemove[k]);
                            }
                        }
                        FieldInfo setF = bvType.GetField("aKY", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                        if (setF != null)
                        {
                            HashSet<string> hs = setF.GetValue(null) as HashSet<string>;
                            if (hs != null)
                            {
                                hs.RemoveWhere(delegate(string s)
                                {
                                    return s != null && (s.IndexOf("T-14", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                         s.IndexOf("T14", StringComparison.OrdinalIgnoreCase) >= 0);
                                });
                            }
                        }
                    }
                    MelonLogger.Msg("[T14Armata] Refreshed GHPCCombatOverhaul top-down X-Ray HUD cache for T-14 Armata.");
                    break;
                }
            }
            catch { }
        }

        private void SafeStep(string label, Action act)
        {
            try { act(); }
            catch (Exception ex) { MelonLogger.Warning("[T14Armata] Step '" + label + "' warning: " + ex.Message); }
        }

        private List<Transform> CollectAllVehicleRoots()
        {
            List<Transform> roots = new List<Transform>();
            HashSet<int> seen = new HashSet<int>();
            roots.Add(transform);
            seen.Add(transform.GetInstanceID());

            LateFollowTarget[] targets = GetComponentsInChildren<LateFollowTarget>(true);
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] == null || targets[i].LateFollowers == null) continue;
                IReadOnlyList<LateFollow> list = targets[i].LateFollowers;
                for (int j = 0; j < list.Count; j++)
                {
                    LateFollow lf = list[j];
                    if (lf == null || lf.transform == null) continue;
                    int id = lf.transform.GetInstanceID();
                    if (seen.Add(id)) roots.Add(lf.transform);
                }
            }

            try
            {
                LateFollow[] allLf = UnityEngine.Object.FindObjectsOfType<LateFollow>();
                for (int i = 0; i < allLf.Length; i++)
                {
                    LateFollow lf = allLf[i];
                    if (lf == null || lf.transform == null) continue;
                    if (_armorRigRoot != null && lf.transform.IsChildOf(_armorRigRoot.transform)) continue;
                    bool ours = false;
                    if (lf.FollowTarget != null && lf.FollowTarget.IsChildOf(transform))
                    {
                        ours = true;
                    }
                    else if (UnitComp != null && LateFollowParentUnitField != null)
                    {
                        object pu = LateFollowParentUnitField.GetValue(lf);
                        if (object.ReferenceEquals(pu, UnitComp)) ours = true;
                    }
                    if (ours)
                    {
                        int id = lf.transform.GetInstanceID();
                        if (seen.Add(id)) roots.Add(lf.transform);
                    }
                }
            }
            catch { }

            return roots;
        }

        private void HideDonorRenderersAcrossAllRoots()
        {
            List<Transform> roots = CollectAllVehicleRoots();
            int newlyHidden = 0;

            for (int rIdx = 0; rIdx < roots.Count; rIdx++)
            {
                Transform root = roots[rIdx];
                if (root == null) continue;
                Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < renderers.Length; i++)
                {
                    Renderer r = renderers[i];
                    if (r == null) continue;
                    if (IsOurVisualNode(r.transform)) continue;
                    if (_armorRigRoot != null && r.transform.IsChildOf(_armorRigRoot.transform)) continue;
                    if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) continue;
                    if (r.GetComponent<ReticleMesh>() != null) continue;
                    if (r.GetComponentInParent<Canvas>() != null) continue;
                    if (r.gameObject.layer == 24) continue;
                    if (r.GetComponentInParent<BodyPartComponentRegistry>() != null) continue;

                    string n = r.gameObject.name.ToLowerInvariant();
                    bool isDonorEraOrExterior =
                        (r.enabled && r.gameObject.activeInHierarchy) ||
                        n.IndexOf("k1") >= 0 || n.IndexOf("era") >= 0 || n.IndexOf("skirt") >= 0 || n.IndexOf("camonet") >= 0;

                    if (isDonorEraOrExterior)
                    {
                        int id = r.GetInstanceID();
                        if (_hiddenDonorIds.Add(id))
                        {
                            _hiddenDonorRenderers.Add(r);
                            newlyHidden++;
                        }
                        r.enabled = false;
                    }
                }
            }

            if (newlyHidden > 0)
            {
                MelonLogger.Msg("[T14Armata] Hidden " + newlyHidden + " donor renderer(s) across " + roots.Count + " root/LateFollow tree(s).");
            }
        }

        private void BuildVisualRig()
        {
            if (!T14MeshAssets.EnsureLoaded(gameObject)) return;

            _turretBone = transform.Find("T80B_rig/HULL/TURRET");
            _gunBone = transform.Find("T80B_rig/HULL/TURRET/gun");

            if (_turretBone == null || _gunBone == null)
            {
                AimablePlatform[] platforms = GetComponentsInChildren<AimablePlatform>(true);
                for (int i = 0; i < platforms.Length; i++)
                {
                    if (platforms[i] == null || platforms[i].Transform == null) continue;
                    string n = (platforms[i].Name + " " + platforms[i].Transform.name).ToLowerInvariant();
                    if (_turretBone == null && n.IndexOf("turret") >= 0) _turretBone = platforms[i].Transform;
                    if (_gunBone == null && (n.IndexOf("gun") >= 0 || n.IndexOf("mantlet") >= 0)) _gunBone = platforms[i].Transform;
                }
            }

            HideDonorRenderersAcrossAllRoots();

            float scale = Mathf.Clamp(T14Config.ModelScale.Value, 0.5f, 2.0f);
            float turretLocalX = 0f;
            float turretLocalZ = 0f;
            if (_turretBone != null)
            {
                _turretStartLocalInRoot = transform.InverseTransformPoint(_turretBone.position);
                turretLocalX = _turretStartLocalInRoot.x;
                turretLocalZ = _turretStartLocalInRoot.z;
                _turretInitFwdInBone = _turretBone.InverseTransformDirection(transform.forward).normalized;
                _turretStartRotOffset = Quaternion.Inverse(_turretBone.rotation) * transform.rotation;
            }
            if (_gunBone != null)
            {
                _gunInitFwdInBone = _gunBone.InverseTransformDirection(transform.forward).normalized;
            }

            int visualLayer = T14MeshAssets.DonorVisualLayer;

            GameObject visualRootGo = new GameObject("T14_VisualRoot");
            visualRootGo.layer = visualLayer;
            visualRootGo.transform.SetParent(transform, false);
            visualRootGo.transform.localPosition = Vector3.zero;
            visualRootGo.transform.localRotation = Quaternion.identity;
            visualRootGo.transform.localScale = Vector3.one;
            _visualRoot = visualRootGo.transform;

            GameObject hullGo = new GameObject("T14_HullAnchor");
            hullGo.layer = visualLayer;
            hullGo.transform.SetParent(_visualRoot, false);
            hullGo.transform.localPosition = new Vector3(turretLocalX, T14Config.HullOffsetY.Value, turretLocalZ + T14Config.HullOffsetZ.Value);
            hullGo.transform.localRotation = Quaternion.identity;
            hullGo.transform.localScale = Vector3.one * scale;
            _hullAnchor = hullGo.transform;

            T14HullSplitResult hullSplit = T14MeshAssets.GetHullSplitParts();
            T14LoadedPart staticHullPart = new T14LoadedPart();
            staticHullPart.Mesh = hullSplit.StaticHullMesh;
            staticHullPart.Materials = hullSplit.StaticHullMats;
            AttachPartMesh(_hullAnchor, "T14_HullMesh", staticHullPart, 0.25f, visualLayer);

            // Attach 18 independently spinning roadwheels/idlers/sprockets & 2 independent cutout scrolling tracks!
            _wheelPivots.Clear();
            _wheelIsRight.Clear();
            _wheelSpinRadii.Clear();
            _wheelAnglesDeg.Clear();
            for (int w = 0; w < hullSplit.Wheels.Count; w++)
            {
                T14WheelMeshPart wp = hullSplit.Wheels[w];
                T14LoadedPart part = new T14LoadedPart();
                part.Mesh = wp.Mesh;
                part.Materials = (wp.Material != null) ? new Material[] { wp.Material } : new Material[0];
                Transform wt = AttachPartMesh(_hullAnchor, wp.Name, part, 0.16f, visualLayer, wp.PivotLocal);
                if (wt != null)
                {
                    _wheelPivots.Add(wt);
                    _wheelIsRight.Add(wp.IsRight);
                    _wheelSpinRadii.Add(wp.SpinRadius);
                    _wheelAnglesDeg.Add(0f);
                }
            }
            if (hullSplit.LeftTrackMesh != null && hullSplit.LeftTrackMat != null)
            {
                _trackMatLeft = hullSplit.LeftTrackMat;
                T14LoadedPart lt = new T14LoadedPart();
                lt.Mesh = hullSplit.LeftTrackMesh;
                lt.Materials = new Material[] { _trackMatLeft };
                AttachPartMesh(_hullAnchor, "T14_Track_L", lt, 0.14f, visualLayer);
            }
            if (hullSplit.RightTrackMesh != null && hullSplit.RightTrackMat != null)
            {
                _trackMatRight = hullSplit.RightTrackMat;
                T14LoadedPart rt = new T14LoadedPart();
                rt.Mesh = hullSplit.RightTrackMesh;
                rt.Materials = new Material[] { _trackMatRight };
                AttachPartMesh(_hullAnchor, "T14_Track_R", rt, 0.14f, visualLayer);
            }

            AddThermalSignature(_hullAnchor, "T14_EngineThermal", new Vector3(0f, 1.35f, -3.2f), 0.85f);

            // Place TurretAnchor cleanly at T-14's exact geometric turret ring, then parent DIRECTLY under _turretBone!
            // This ensures:
            //  1) Zero-lag native turret rotation & ammo cook-off turret blow-off
            //  2) GHPCCombatOverhaul bottom-left X-Ray HUD cleanly separates T-14 Hull vs rotating T-14 Turret+Gun!
            GameObject turretGo = new GameObject("T14_TurretAnchor");
            turretGo.layer = visualLayer;
            turretGo.transform.SetParent(_hullAnchor, false);
            turretGo.transform.localPosition = new Vector3(0f, TURRET_RING_Y + T14Config.TurretOffsetY.Value, T14Config.TurretOffsetZ.Value);
            turretGo.transform.localRotation = Quaternion.identity;
            turretGo.transform.localScale = Vector3.one;
            TurretAnchor = turretGo.transform;

            if (_turretBone != null)
            {
                TurretAnchor.SetParent(_turretBone, true);
                _turretParentedToBone = true;
            }

            T14LoadedPart staticTurretPart, crwsPart, crwsGunPart;
            T14MeshAssets.GetTurretSplitParts(RWS_RIG_LOCAL, RWS_GUN_PIVOT_IN_RIG, out staticTurretPart, out crwsPart, out crwsGunPart);
            AttachPartMesh(TurretAnchor, "T14_TurretMesh", staticTurretPart, 0.22f, visualLayer);

            GameObject crwsPivotGo = new GameObject("T14_CRWS_VisualPivot");
            crwsPivotGo.layer = visualLayer;
            crwsPivotGo.transform.SetParent(TurretAnchor, false);
            crwsPivotGo.transform.localPosition = RWS_RIG_LOCAL;
            crwsPivotGo.transform.localRotation = Quaternion.identity;
            crwsPivotGo.transform.localScale = Vector3.one;
            _crwsVisualTransform = crwsPivotGo.transform;

            if (crwsPart != null)
            {
                AttachPartMesh(_crwsVisualTransform, "T14_CRWS_Mesh", crwsPart, 0.24f, visualLayer);
            }

            GameObject crwsGunPivotGo = new GameObject("T14_CRWS_GunPivot");
            crwsGunPivotGo.layer = visualLayer;
            crwsGunPivotGo.transform.SetParent(_crwsVisualTransform, false);
            crwsGunPivotGo.transform.localPosition = RWS_GUN_PIVOT_IN_RIG;
            crwsGunPivotGo.transform.localRotation = Quaternion.identity;
            crwsGunPivotGo.transform.localScale = Vector3.one;
            _crwsGunVisualTransform = crwsGunPivotGo.transform;

            if (crwsGunPart != null)
            {
                AttachPartMesh(_crwsGunVisualTransform, "T14_CRWS_GunMesh", crwsGunPart, 0.28f, visualLayer);
            }

            GameObject gunGo = new GameObject("T14_GunAnchor");
            gunGo.layer = visualLayer;
            gunGo.transform.SetParent(TurretAnchor, false);
            gunGo.transform.localPosition = new Vector3(0f, GUN_LOCAL_Y + T14Config.GunOffsetY.Value, GUN_LOCAL_Z + T14Config.GunOffsetZ.Value);
            gunGo.transform.localRotation = Quaternion.identity;
            gunGo.transform.localScale = Vector3.one;
            GunAnchor = gunGo.transform;

            AttachPartMesh(GunAnchor, "T14_GunMesh", T14MeshAssets.GetGunPart(), 0.35f, visualLayer);

            _rigReady = true;
            MelonLogger.Msg("[T14Armata] Mounted visual rig (turretZ=" + turretLocalZ.ToString("F2") + ", turretParentedToBone=" + _turretParentedToBone + ", visualLayer=" + visualLayer + ")");
        }

        private Transform AttachPartMesh(Transform parent, string name, T14LoadedPart part, float heatValue, int layer)
        {
            return AttachPartMesh(parent, name, part, heatValue, layer, Vector3.zero);
        }

        private Transform AttachPartMesh(Transform parent, string name, T14LoadedPart part, float heatValue, int layer, Vector3 localPos)
        {
            if (part == null || part.Mesh == null) return null;
            GameObject go = new GameObject(name);
            go.layer = layer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = part.Mesh;

            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = part.Materials;
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;

            _t14Renderers.Add(mr);
            _t14NormalMaterials.Add(part.Materials);
            Material ghost = T14MeshAssets.GetXrayGhostMaterial();
            Material[] ghostArr = new Material[part.Materials.Length];
            for (int i = 0; i < ghostArr.Length; i++)
            {
                ghostArr[i] = (ghost != null) ? ghost : part.Materials[i];
            }
            _t14GhostMaterials.Add(ghostArr);

            try
            {
                HeatSource hs = go.AddComponent<HeatSource>();
                hs.Heat = heatValue;
            }
            catch { }
            return go.transform;
        }

        private static void AddThermalSignature(Transform parent, string name, Vector3 localPos, float heatValue)
        {
            try
            {
                GameObject go = new GameObject(name);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = localPos;
                HeatSource hs = go.AddComponent<HeatSource>();
                hs.Heat = heatValue;
            }
            catch { }
        }

        private void FixedUpdate()
        {
            if (!_rigReady || _nwhChassis == null || _nwhChassis.VehicleController == null) return;
            try
            {
                var vc = _nwhChassis.VehicleController;
                var tr = vc.transmission;
                var eng = vc.engine;
                if (tr == null || eng == null || tr.ReverseGears == null || tr.ReverseGears.Count <= 1) return;

                float vInput = (vc.input != null) ? vc.input.Vertical : 0f;
                int gear = tr.Gear;

                // Ensure NWH rapidly upshifts/downshifts through ALL mirrored reverse gears up to ~78 km/h!
                if (gear < 0 && Time.fixedTime - _lastRevShiftTime > 0.14f)
                {
                    int revIndex = -gear;
                    float rpm = eng.RPM;
                    float shiftUp = (tr.targetShiftUpRPM > 100f) ? tr.targetShiftUpRPM : (eng.maxRPM * 0.80f);
                    float shiftDown = (tr.targetShiftDownRPM > 100f) ? tr.targetShiftDownRPM : (eng.minRPM + (eng.maxRPM - eng.minRPM) * 0.34f);

                    if (vInput < -0.15f && rpm >= shiftUp * 0.84f && revIndex < tr.ReverseGears.Count)
                    {
                        tr.ShiftInto(gear - 1, false);
                        _lastRevShiftTime = Time.fixedTime;
                    }
                    else if (revIndex > 1 && rpm <= shiftDown * 1.02f)
                    {
                        tr.ShiftInto(gear + 1, false);
                        _lastRevShiftTime = Time.fixedTime;
                    }
                }

                // T-14 bidirectional cross-drive launch assist so reverse acceleration matches forward (~4.2 m/s^2, capped at maxKmh)!
                // Only engage when already in neutral/reverse gear (gear <= 0) or nearly stopped, so forward braking stays smooth!
                if (_vehicleRb == null) _vehicleRb = GetComponent<Rigidbody>();
                if (_vehicleRb != null && !_vehicleRb.isKinematic && vInput < -0.15f && Vector3.Dot(transform.up, Vector3.up) > 0.72f)
                {
                    float fwdSpeed = Vector3.Dot(_vehicleRb.velocity, transform.forward);
                    if (gear <= 0 || fwdSpeed < 0.8f)
                    {
                        float maxMs = Mathf.Clamp(T14Config.MaxSpeedKmh.Value, 55f, 95f) / 3.6f;
                        float revSpeed = -fwdSpeed;
                        if (revSpeed < maxMs - 0.5f)
                        {
                            float strength = Mathf.Clamp01(Mathf.Abs(vInput));
                            _vehicleRb.AddForce(-transform.forward * (_vehicleRb.mass * 4.2f * strength), ForceMode.Force);
                        }
                    }
                }
            }
            catch { }
        }

        private void Update()
        {
            if (!_rigReady) return;

            // Keep 125mm Main Gun muzzle locked BEFORE WeaponSystem.Fire() and spin roadwheels + scroll tracks for ALL T-14s (player & AI)!
            SyncAnchorsAndWeaponMuzzles();
            UpdateWheelsAndTracks();

            if (UnitComp == null || UnitComp.Destroyed || UnitComp.UnitIncapacitated)
            {
                StopRwsAudio();
                TrackedTarget = null;
                HunterKillerActive = false;
                return;
            }

            if (PlayerInput.Instance == null || PlayerInput.Instance.CurrentPlayerUnit != UnitComp)
            {
                if (ActivePlayerT14 == this) ActivePlayerT14 = null;
                IsRws3pActive = false;
                StopRwsAudio();
                return;
            }
            ActivePlayerT14 = this;

            // 1. Quick 1-key RWS Weapon Toggle ('V', like T-90M!) -> selects REAL WeaponSystemRole.RoofGun (works in BOTH optic & 3rd-person!)
            if (RwsWeaponInfo != null && MainWeaponInfo != null && !PlayerInput.Instance.BlockKeyboardInput && Input.GetKeyDown(KeyCode.V))
            {
                ToggleRwsWeaponSelection();
            }

            CameraSlot active = CameraSlot.ActiveInstance;
            bool inCommanderRws = (active != null && CommanderRwsSlot != null &&
                (active == CommanderRwsSlot || active == CommanderRwsSlot.LinkedNightSight));
            bool inGunnerOptic = (active != null && !active.IsExterior && !inCommanderRws);
            bool isThermal = (active != null && active.VisionType == NightVisionType.Thermal);
            bool rwsWeaponActive = false;
            try
            {
                if (RoofWeapon != null && PlayerInput.Instance != null)
                {
                    if (PlayerInput.Instance.CurrentPlayerWeapon != null && PlayerInput.Instance.CurrentPlayerWeapon.Weapon == RoofWeapon)
                        rwsWeaponActive = true;
                    ICrewBrain curBrain = PlayerInput.Instance.CurrentPlayerCrewBrain;
                    if (!rwsWeaponActive && curBrain != null && curBrain.WeaponsModule != null &&
                        curBrain.WeaponsModule.ActiveWeapon != null && curBrain.WeaponsModule.ActiveWeapon.Weapon == RoofWeapon)
                        rwsWeaponActive = true;
                }
            }
            catch { }
            if (rwsWeaponActive) _rwsSelectedFlag = true;
            if (inCommanderRws) _rwsSelectedFlag = true;
            bool isExteriorCam = (active == null || active.IsExterior);
            if (!isExteriorCam && inGunnerOptic) _rwsSelectedFlag = false;
            bool rwsInExterior = isExteriorCam && (_rwsSelectedFlag || rwsWeaponActive);
            IsRws3pActive = rwsInExterior;

            // Keep zoom level (FovIndex) 100% synced bidirectionally between Day & Thermal sights (Gunner & RWS)!
            SyncDayThermalSightZoom(active);

            // Keep PlayerInput wired to our 48-rd VehicleSmokeManager whenever controlling this T-14
            if (_smokeManager != null && PlayerSmokeMgrField != null && PlayerInput.Instance != null)
            {
                VehicleSmokeManager curSmk = PlayerSmokeMgrField.GetValue(PlayerInput.Instance) as VehicleSmokeManager;
                if (curSmk != _smokeManager) PlayerSmokeMgrField.SetValue(PlayerInput.Instance, _smokeManager);
            }

            // 2. Digital Target Detection, Size-Adaptive Outline & Active Auto-Tracker ('X' key)
            if ((inGunnerOptic && isThermal) || inCommanderRws)
            {
                UpdateTargetTrackerAndOutline(active, inCommanderRws);
            }
            else
            {
                HasTargetOutlineRect = false;
                HasHoveredTarget = false;
                HasLeadScreenPos = false;
                if (TrackedTarget != null && (active == null || active.IsExterior))
                {
                    TrackedTarget = null;
                }
            }

            // 2A. Guarantee native RWS AmmoFeed actually chambered the donor bullet (fixes bAmmo='null' / able=False in RWS Day & TVD!)
            if (RoofWeapon != null && _rwsFeedFixAttempts < 3 && RoofWeapon.Feed != null &&
                RoofWeapon.Feed.AmmoTypeInBreech == null && !RoofWeapon.Feed.Reloading)
            {
                EnsureRwsFeedLoaded(RoofWeapon.Feed);
            }

            // 2C. Keep 3UBK25 Sokol-V ATGM guidance aligned straight down the active gunner sight crosshair
            SyncAtgmGuidanceProxy(active, inCommanderRws);

            // 2D. Lightweight threat scanner for enemy vehicles & infantry actively aiming at us
            if (T14Config.ShowThreatHighlight.Value)
            {
                UpdateThreatHighlights();
            }
            else if (ActiveThreats.Count > 0)
            {
                ActiveThreats.Clear();
            }

            // 2E. Javelin-style IR Top-Attack ATGM mode toggle ('J') & automatic crosshair lock acquisition
            UpdateTopAttackAtgmSeeker(active, inCommanderRws);

            // 3. Hunter-Killer Designate ('T' / 'H') & Instant Gunner Handoff ('Shift + T')
            UpdateHunterKillerSystem(active, inCommanderRws);

            if (inCommanderRws)
            {
                if (!_wasInCommanderRws)
                {
                    _wasInCommanderRws = true;
                    if (!_rwsAnglesInit && TurretAnchor != null)
                    {
                        _rwsAnglesInit = true;
                        _rwsWorldYaw = TurretAnchor.eulerAngles.y;
                        _rwsPitch = 0f;
                    }
                }
                HandleCommanderRwsControls(active);
            }
            else if (rwsInExterior)
            {
                if (!_rwsAnglesInit && TurretAnchor != null)
                {
                    _rwsAnglesInit = true;
                    _rwsWorldYaw = TurretAnchor.eulerAngles.y;
                    _rwsPitch = 0f;
                }
                HandleExteriorRwsAim(rwsWeaponActive);
            }
            else
            {
                if (_wasInCommanderRws)
                {
                    _wasInCommanderRws = false;
                    if (_rwsThermalEnabled && CommanderRwsSlot != null && CommanderRwsSlot.LinkedNightSight == null)
                    {
                        _rwsThermalEnabled = false;
                        CommanderRwsSlot.VisionType = NightVisionType.None;
                        if (FLIRCamera.Instance != null && (active == null || active.VisionType != NightVisionType.Thermal))
                        {
                            FLIRCamera.Instance.enabled = false;
                        }
                    }
                }
                StopRwsAudio();
            }
        }

        private static void CopyFovIndex(CameraSlot fromSlot, CameraSlot toSlot, bool forceUpdate)
        {
            if (fromSlot == null || toSlot == null || fromSlot == toSlot || CameraSlotFovIndexField == null) return;
            try
            {
                int maxIdx = (toSlot.OtherFovs != null) ? toSlot.OtherFovs.Length : 0;
                int idx = Mathf.Clamp(fromSlot.FovIndex, 0, maxIdx);
                if (toSlot.FovIndex != idx)
                {
                    CameraSlotFovIndexField.SetValue(toSlot, idx);
                    if (forceUpdate) toSlot.ForceUpdateFov();
                }
                else if (forceUpdate && toSlot == CameraSlot.ActiveInstance)
                {
                    toSlot.ForceUpdateFov();
                }
            }
            catch { }
        }

        private void SyncDayThermalSightZoom(CameraSlot active)
        {
            if (active == null)
            {
                _lastPlayerSlot = null;
                return;
            }

            CameraSlot gDay = GunnerDaySlot;
            CameraSlot gTherm = (GunnerThermalSlot != null) ? GunnerThermalSlot : (gDay != null ? gDay.LinkedNightSight : null);
            CameraSlot rDay = CommanderRwsSlot;
            CameraSlot rTherm = (rDay != null) ? rDay.LinkedNightSight : null;

            bool switched = (active != _lastPlayerSlot);
            if (active == gDay && gTherm != null)
            {
                if (switched && _lastPlayerSlot == gTherm) CopyFovIndex(gTherm, gDay, true);
                else CopyFovIndex(gDay, gTherm, false);
            }
            else if (active == gTherm && gDay != null)
            {
                if (switched && _lastPlayerSlot == gDay) CopyFovIndex(gDay, gTherm, true);
                else CopyFovIndex(gTherm, gDay, false);
            }
            else if (active == rDay && rTherm != null)
            {
                if (switched && _lastPlayerSlot == rTherm) CopyFovIndex(rTherm, rDay, true);
                else CopyFovIndex(rDay, rTherm, false);
            }
            else if (active == rTherm && rDay != null)
            {
                if (switched && _lastPlayerSlot == rDay) CopyFovIndex(rDay, rTherm, true);
                else CopyFovIndex(rTherm, rDay, false);
            }
            _lastPlayerSlot = active;
        }

        private void HandleExteriorRwsAim(bool nativeRoofSelected)
        {
            if (RwsYawPlatform == null || RwsPitchPlatform == null || Camera.main == null) return;
            if (Time.timeScale <= 0f) return;

            Vector3 camPos = Camera.main.transform.position;
            Vector3 camFwd = Camera.main.transform.forward;
            Vector3 aimPoint = camPos + camFwd * 400f;
            float bestDist = 400f;

            RaycastHit[] hits = Physics.RaycastAll(camPos, camFwd, 2500f);
            float closest = 1e9f;
            for (int i = 0; i < hits.Length; i++)
            {
                Transform ht = hits[i].transform;
                if (ht == null) continue;
                if (ht == transform || ht.IsChildOf(transform)) continue;
                if (_armorRigRoot != null && ht.IsChildOf(_armorRigRoot.transform)) continue;
                if (_visualRoot != null && ht.IsChildOf(_visualRoot)) continue;
                if (hits[i].distance < 2.5f) continue;
                if (hits[i].distance < closest)
                {
                    closest = hits[i].distance;
                    aimPoint = hits[i].point;
                    bestDist = hits[i].distance;
                }
            }
            RwsLastLasedRange = bestDist;

            Vector3 dir = aimPoint - RwsYawPlatform.transform.position;
            if (dir.sqrMagnitude < 0.01f) return;
            dir.Normalize();

            float targetYaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            float targetPitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg, -60f, 15f);

            _rwsWorldYaw = Mathf.MoveTowardsAngle(_rwsWorldYaw, targetYaw, 180f * Time.deltaTime);
            _rwsPitch = Mathf.MoveTowards(_rwsPitch, targetPitch, 120f * Time.deltaTime);

            Quaternion yawOnlyRot = Quaternion.Euler(0f, _rwsWorldYaw, 0f);
            Quaternion desiredWorldRot = Quaternion.Euler(_rwsPitch, _rwsWorldYaw, 0f);
            Vector3 horizDir = yawOnlyRot * Vector3.forward;
            Vector3 desiredAimDir = desiredWorldRot * Vector3.forward;

            RwsYawPlatform.transform.rotation = yawOnlyRot;
            RwsPitchPlatform.transform.localRotation = Quaternion.Euler(_rwsPitch, 0f, 0f);
            try
            {
                RwsYawPlatform.ForceAimVectorNow(horizDir);
                RwsPitchPlatform.ForceAimVectorNow(desiredAimDir);
            }
            catch { }

            if (!_loggedRws3pOnce)
            {
                _loggedRws3pOnce = true;
                MelonLogger.Msg("[T14Armata][RWS] 3P aiming active: yawActive=" + RwsYawPlatform.gameObject.activeInHierarchy +
                    " targetYaw=" + targetYaw.ToString("F1") + " targetPitch=" + targetPitch.ToString("F1") + " nativeRoof=" + nativeRoofSelected);
            }

            if (nativeRoofSelected && RoofWeapon != null)
            {
                RwsAmmoRemaining = RoofWeapon.CurrentClipRemainingCount;
                StopRwsAudio();
                return;
            }

            bool triggerHeld = !PlayerInput.Instance.BlockKeyboardInput && (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0));
            if (triggerHeld && RwsAmmoRemaining > 0)
            {
                StartRwsAudio();
                if (Time.time >= _rwsNextFireTime)
                {
                    _rwsNextFireTime = Time.time + 0.092f;
                    FireRwsRound();
                }
            }
            else
            {
                StopRwsAudio();
            }
        }

        private void ToggleRwsWeaponSelection()
        {
            try
            {
                bool switchToRws = !_rwsSelectedFlag;
                _rwsSelectedFlag = switchToRws;
                WeaponSystemInfo next = switchToRws ? RwsWeaponInfo : MainWeaponInfo;

                if (next != null && PlayerInput.Instance != null)
                {
                    ICrewBrain curBrain = PlayerInput.Instance.CurrentPlayerCrewBrain;
                    if (curBrain != null && curBrain.WeaponsModule != null) curBrain.WeaponsModule.ActiveWeapon = next;
                    ICrewBrain gBrain = (PlayerGunnerBrainField != null) ? (PlayerGunnerBrainField.GetValue(PlayerInput.Instance) as ICrewBrain) : null;
                    if (gBrain != null && gBrain != curBrain && gBrain.WeaponsModule != null) gBrain.WeaponsModule.ActiveWeapon = next;

                    if (CameraManager.Instance != null)
                    {
                        if (CameraManagerAttachSlotMethod != null && !CameraManager.Instance.ExteriorMode)
                        {
                            CameraSlot targetSlot = switchToRws ? CommanderRwsSlot : GunnerDaySlot;
                            if (targetSlot != null)
                            {
                                CameraManagerAttachSlotMethod.Invoke(CameraManager.Instance, new object[] { targetSlot });
                            }
                        }
                    }
                    MelonLogger.Msg("[T14Armata][RWS] V toggled -> " + (switchToRws ? "12.7mm Kord RWS" : "125mm Main Gun") +
                        " (exterior=" + (CameraManager.Instance != null && CameraManager.Instance.ExteriorMode) + ")");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata][RWS] ToggleRwsWeaponSelection warning: " + ex.Message);
            }
        }

        private static void SetFcsRangeSafe(FireControlSystem fcs, float rangeM)
        {
            if (fcs == null || FcsSetRangeMethod == null) return;
            try { FcsSetRangeMethod.Invoke(fcs, new object[] { rangeM, false }); } catch { }
        }

        private void SelectMainGunForHunterKiller()
        {
            try
            {
                ICrewBrain brain = PlayerInput.Instance.CurrentPlayerCrewBrain;
                if (brain != null && brain.WeaponsModule != null && MainWeaponInfo != null)
                {
                    brain.WeaponsModule.ActiveWeapon = MainWeaponInfo;
                }
                if (CameraManager.Instance != null)
                {
                    if (CameraManager.Instance.ExteriorMode)
                    {
                        CameraManager.Instance.ToggleCameraSlotSet();
                    }
                    if (CameraManagerAttachSlotMethod != null && GunnerDaySlot != null)
                    {
                        CameraManagerAttachSlotMethod.Invoke(CameraManager.Instance, new object[] { GunnerDaySlot });
                    }
                }
            }
            catch { }
        }

        private void UpdateHunterKillerSystem(CameraSlot active, bool inCommanderRws)
        {
            if (MainFcs == null || Camera.main == null) return;

            bool canDesignate = inCommanderRws || (active != null && active.IsExterior);
            bool shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            bool ctrlHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

            // Hunter-Killer Designate: use 'H' inside RWS so plain 'T' cleanly toggles Day TV <-> B&W TVD!
            // Outside RWS (exterior view), both 'T' and 'H' still designate Hunter-Killer targets.
            bool hkPressed = inCommanderRws
                ? Input.GetKeyDown(KeyCode.H)
                : (Input.GetKeyDown(KeyCode.T) || Input.GetKeyDown(KeyCode.H));
            if (canDesignate && !ctrlHeld && !shiftHeld && !PlayerInput.Instance.BlockKeyboardInput && hkPressed)
            {
                Vector3 hkPoint;
                float hkDist;
                Unit hkUnit = null;

                if (TrackedTarget != null && !TrackedTarget.Destroyed)
                {
                    hkUnit = TrackedTarget;
                    hkPoint = GetUnitCenterWorld(TrackedTarget);
                    hkDist = Vector3.Distance(Camera.main.transform.position, hkPoint);
                }
                else
                {
                    RaycastHit hit;
                    Vector3 camPos = Camera.main.transform.position;
                    Vector3 camFwd = Camera.main.transform.forward;
                    if (Physics.Raycast(camPos + camFwd * 3.0f, camFwd, out hit, 5000f))
                    {
                        hkPoint = hit.point;
                        hkDist = hit.distance;
                        hkUnit = CodeUtils.GetParentUnitFollowAware(hit.transform);
                        if (hkUnit == UnitComp) hkUnit = null;
                    }
                    else
                    {
                        hkDist = 1500f;
                        hkPoint = camPos + camFwd * hkDist;
                    }
                }

                HunterKillerActive = true;
                HunterKillerAligned = false;
                HunterKillerWorldPoint = hkPoint;
                HunterKillerRangeM = Mathf.Clamp(hkDist, 100f, 5000f);
                HunterKillerTargetUnit = hkUnit;
                _hkStartTime = Time.time;

                try
                {
                    SetFcsRangeSafe(MainFcs, HunterKillerRangeM);
                    MainFcs.SetAimWorldPosition(HunterKillerWorldPoint);
                }
                catch { }

                // Shift + T: Instant Commander Override -> slew turret AND jump straight to Gunner Sight ready to fire!
                if (shiftHeld)
                {
                    SelectMainGunForHunterKiller();
                }
            }

            if (HunterKillerActive)
            {
                if (HunterKillerTargetUnit != null && !HunterKillerTargetUnit.Destroyed)
                {
                    HunterKillerWorldPoint = GetUnitCenterWorld(HunterKillerTargetUnit);
                    HunterKillerRangeM = Mathf.Clamp(Vector3.Distance(transform.position, HunterKillerWorldPoint), 100f, 5000f);
                }

                bool inGunner = (active != null && !active.IsExterior && !inCommanderRws);
                if (inGunner && HunterKillerAligned && (Mathf.Abs(Input.GetAxis("Mouse X")) > 0.25f || Mathf.Abs(Input.GetAxis("Mouse Y")) > 0.25f))
                {
                    HunterKillerActive = false;
                    return;
                }
                if (Time.time - _hkStartTime > 12f)
                {
                    HunterKillerActive = false;
                    return;
                }

                try
                {
                    MainFcs.SetAimWorldPosition(HunterKillerWorldPoint);
                    SetFcsRangeSafe(MainFcs, HunterKillerRangeM);
                }
                catch { }

                if (GunAnchor != null)
                {
                    Vector3 toTarget = (HunterKillerWorldPoint - GunAnchor.position).normalized;
                    HunterKillerAngleErr = Vector3.Angle(GunAnchor.forward, toTarget);
                    if (HunterKillerAngleErr < 2.2f)
                    {
                        HunterKillerAligned = true;
                    }
                }
            }
        }

        private void UpdateTargetTrackerAndOutline(CameraSlot activeSlot, bool inCommanderRws)
        {
            HasTargetOutlineRect = false;
            HasHoveredTarget = false;
            HasLeadScreenPos = false;

            if (Camera.main == null) return;

            if (_cachedSceneUnits == null || Time.time - _lastTrackRefreshTime > 3.5f)
            {
                _lastTrackRefreshTime = Time.time;
                _cachedSceneUnits = UnityEngine.Object.FindObjectsOfType<Unit>();
            }

            // Toggle active Auto-Tracker Lock with 'X' key (just like T-90M!)
            if (!PlayerInput.Instance.BlockKeyboardInput && Input.GetKeyDown(KeyCode.X))
            {
                if (TrackedTarget != null)
                {
                    TrackedTarget = null;
                    _hasPrevTargetPos = false;
                    _smoothedTargetVel = Vector3.zero;
                }
                else
                {
                    Unit candidate = FindBestVisibleTargetNearCrosshair(4.0f);
                    if (candidate != null)
                    {
                        TrackedTarget = candidate;
                        _prevTargetPos = GetUnitCenterWorld(candidate);
                        _hasPrevTargetPos = true;
                        _smoothedTargetVel = Vector3.zero;
                        _targetOccludedTimer = 0f;
                    }
                }
            }

            if (TrackedTarget != null)
            {
                if (TrackedTarget.Destroyed || !TrackedTarget.gameObject.activeInHierarchy)
                {
                    TrackedTarget = null;
                    _hasPrevTargetPos = false;
                }
                else
                {
                    Vector3 center = GetUnitCenterWorld(TrackedTarget);
                    bool los = HasLineOfSightToUnit(TrackedTarget, center);
                    if (!los)
                    {
                        _targetOccludedTimer += Time.deltaTime;
                        if (_targetOccludedTimer > 2.0f)
                        {
                            TrackedTarget = null;
                            _hasPrevTargetPos = false;
                        }
                    }
                    else
                    {
                        _targetOccludedTimer = 0f;
                    }
                }
            }

            // Determine which target to outline: hard-locked TrackedTarget OR passive crosshair-aimed HoveredTarget!
            Unit displayTarget = TrackedTarget;
            if (displayTarget == null)
            {
                HoveredTarget = FindBestVisibleTargetNearCrosshair(2.4f);
                HasHoveredTarget = (HoveredTarget != null);
                displayTarget = HoveredTarget;
            }

            if (displayTarget == null) return;

            Vector3 tgtCenter = GetUnitCenterWorld(displayTarget);
            TargetDistanceM = Vector3.Distance(Camera.main.transform.position, tgtCenter);

            Rect box;
            if (TryProjectUnitScreenBounds(displayTarget, out box))
            {
                TargetOutlineRect = box;
                HasTargetOutlineRect = true;
            }

            if (TrackedTarget != null && displayTarget == TrackedTarget)
            {
                float dt = Mathf.Max(0.001f, Time.deltaTime);
                if (_hasPrevTargetPos)
                {
                    Vector3 instVel = (tgtCenter - _prevTargetPos) / dt;
                    if (instVel.magnitude < 50f)
                    {
                        _smoothedTargetVel = Vector3.Lerp(_smoothedTargetVel, instVel, Mathf.Clamp01(dt * 5.0f));
                    }
                }
                _prevTargetPos = tgtCenter;
                _hasPrevTargetPos = true;
                TargetSpeedKmh = _smoothedTargetVel.magnitude * 3.6f;

                float muzzleVel = 1800f;
                if (inCommanderRws)
                {
                    muzzleVel = (RwsAmmoType != null && RwsAmmoType.MuzzleVelocity > 100f) ? RwsAmmoType.MuzzleVelocity : 850f;
                }
                else if (MainWeapon != null && MainWeapon.CurrentAmmoType != null && MainWeapon.CurrentAmmoType.MuzzleVelocity > 100f)
                {
                    muzzleVel = MainWeapon.CurrentAmmoType.MuzzleVelocity;
                }

                float tof = TargetDistanceM / Mathf.Max(200f, muzzleVel);
                Vector3 leadWorld = tgtCenter + _smoothedTargetVel * tof;

                Vector3 leadSp = Camera.main.WorldToScreenPoint(leadWorld);
                if (leadSp.z > 0.5f)
                {
                    LeadScreenPos = new Vector2(leadSp.x, Screen.height - leadSp.y);
                    HasLeadScreenPos = true;
                }

                if (inCommanderRws)
                {
                    RwsLastLasedRange = TargetDistanceM;
                    if (RwsFcs != null)
                    {
                        try
                        {
                            SetFcsRangeSafe(RwsFcs, Mathf.Clamp(TargetDistanceM, 50f, 3000f));
                            if (TargetSpeedKmh > 1.5f) RwsFcs.SetAimWorldPosition(leadWorld);
                        }
                        catch { }
                    }
                }
                else if (MainFcs != null)
                {
                    try
                    {
                        SetFcsRangeSafe(MainFcs, Mathf.Clamp(TargetDistanceM, 100f, 5000f));
                        bool firingHeld = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);
                        if (!firingHeld && TargetSpeedKmh > 1.5f)
                        {
                            MainFcs.SetAimWorldPosition(leadWorld);
                        }
                    }
                    catch { }
                }
            }
            else
            {
                TargetSpeedKmh = 0f;
            }
        }

        private void EnsureRwsFeedLoaded(AmmoFeed rwsFeed)
        {
            if (rwsFeed == null || _cachedKordClip == null) return;
            _rwsFeedFixAttempts++;
            try
            {
                if (rwsFeed.ReadyRack != null && rwsFeed.ReadyRack.StoredClips != null && rwsFeed.ReadyRack.StoredClips.Count == 0)
                {
                    rwsFeed.ReadyRack.StoredClips.Add(_cachedKordClip);
                    rwsFeed.ReadyRack.StoredClips.Add(_cachedKordClip);
                }
                if (FeedQueuedClipField != null) FeedQueuedClipField.SetValue(rwsFeed, _cachedKordClip);
                if (FeedLockedClipField != null) FeedLockedClipField.SetValue(rwsFeed, _cachedKordClip);

                Queue<AmmoType> lc = (FeedLoadedClipGetter != null) ? (FeedLoadedClipGetter.Invoke(rwsFeed, null) as Queue<AmmoType>) : null;
                if (lc == null || lc.Count == 0)
                {
                    if (FeedTryClipMethod != null) FeedTryClipMethod.Invoke(rwsFeed, new object[] { 0 });
                    lc = (FeedLoadedClipGetter != null) ? (FeedLoadedClipGetter.Invoke(rwsFeed, null) as Queue<AmmoType>) : null;
                }
                if (rwsFeed.AmmoTypeInBreech == null && FeedTryRoundMethod != null)
                {
                    FeedTryRoundMethod.Invoke(rwsFeed, new object[] { false });
                }

                int cnt = (lc != null) ? lc.Count : -1;
                string bName = (rwsFeed.AmmoTypeInBreech != null) ? rwsFeed.AmmoTypeInBreech.Name : "null";
                MelonLogger.Msg("[T14Armata][RWS] EnsureRwsFeedLoaded #" + _rwsFeedFixAttempts +
                    ": bAmmo='" + bName + "', loadedClipCount=" + cnt + ", able=" + (RoofWeapon != null && RoofWeapon.AbleToFire));
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata][RWS] EnsureRwsFeedLoaded warning: " + ex.Message);
            }
        }

        private Unit FindBestVisibleTargetNearCrosshair(float maxAngleDeg)
        {
            if (_cachedSceneUnits == null || Camera.main == null) return null;

            Vector3 camPos = Camera.main.transform.position;
            Vector3 camFwd = Camera.main.transform.forward;

            RaycastHit hit;
            if (Physics.Raycast(camPos + camFwd * 3.0f, camFwd, out hit, 5000f))
            {
                Unit direct = CodeUtils.GetParentUnitFollowAware(hit.transform);
                if (direct != null && direct != UnitComp && !direct.Destroyed)
                {
                    return direct;
                }
            }

            Unit best = null;
            float bestAng = maxAngleDeg;
            for (int i = 0; i < _cachedSceneUnits.Length; i++)
            {
                Unit u = _cachedSceneUnits[i];
                if (u == null || u == UnitComp || u.Destroyed || !u.gameObject.activeInHierarchy) continue;

                Vector3 c = GetUnitCenterWorld(u);
                Vector3 toU = c - camPos;
                float dist = toU.magnitude;
                if (dist < 12f || dist > 5000f) continue;

                float ang = Vector3.Angle(camFwd, toU / dist);
                if (ang < bestAng && HasLineOfSightToUnit(u, c))
                {
                    bestAng = ang;
                    best = u;
                }
            }
            return best;
        }

        private bool HasLineOfSightToUnit(Unit target, Vector3 targetCenter)
        {
            if (Camera.main == null || target == null) return false;
            Vector3 start = Camera.main.transform.position + Camera.main.transform.forward * 2.5f;
            Vector3 dir = targetCenter - start;
            float dist = dir.magnitude;
            if (dist < 2f) return true;

            RaycastHit hit;
            if (Physics.Raycast(start, dir / dist, out hit, dist - 1.5f))
            {
                Unit hitU = CodeUtils.GetParentUnitFollowAware(hit.transform);
                if (hitU == target || hitU == UnitComp) return true;
                return false;
            }
            return true;
        }

        internal static Vector3 GetUnitCenterWorld(Unit u)
        {
            if (u == null) return Vector3.zero;
            Bounds b;
            if (TryGetUnitWorldBounds(u, out b)) return b.center;
            return u.transform.position + Vector3.up * 1.2f;
        }

        internal static bool TryGetUnitWorldBounds(Unit u, out Bounds result)
        {
            result = new Bounds();
            if (u == null) return false;

            int id = u.GetInstanceID();
            float now = Time.time;
            CachedUnitBounds cb;
            if (!UnitBoundsCache.TryGetValue(id, out cb))
            {
                if (UnitBoundsCache.Count > 256) UnitBoundsCache.Clear();
                cb = new CachedUnitBounds();
                UnitBoundsCache[id] = cb;
            }

            if (now < cb.NextBoundsTime && cb.WorldBounds.size.sqrMagnitude > 0.01f)
            {
                result = cb.WorldBounds;
                return true;
            }

            Vector3 refPos = u.transform.position;
            if (cb.Renderers == null || now >= cb.NextRendScanTime)
            {
                cb.Renderers = u.GetComponentsInChildren<Renderer>(false);
                cb.NextRendScanTime = now + 4.0f;
            }

            bool hasAny = false;
            Renderer[] rends = cb.Renderers;
            if (rends != null)
            {
                for (int i = 0; i < rends.Length; i++)
                {
                    Renderer r = rends[i];
                    if (r == null || !r.enabled) continue;
                    if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) continue;
                    Bounds rb = r.bounds;
                    if (rb.size.sqrMagnitude < 0.01f) continue;
                    if ((rb.center - refPos).sqrMagnitude > 49f || rb.size.magnitude > 18f) continue;
                    if (!hasAny) { result = rb; hasAny = true; }
                    else result.Encapsulate(rb);
                }
            }

            if (!hasAny)
            {
                result = new Bounds(refPos + Vector3.up * 1.2f, new Vector3(3.2f, 2.2f, 6.2f));
            }
            cb.WorldBounds = result;
            cb.NextBoundsTime = now + 0.20f;
            return true;
        }

        private static bool TryProjectUnitScreenBounds(Unit u, out Rect screenRect)
        {
            screenRect = new Rect();
            if (u == null || Camera.main == null) return false;

            Bounds b;
            if (!TryGetUnitWorldBounds(u, out b)) return false;

            Vector3 c = b.center;
            Vector3 e = b.extents;
            float minX = 1e9f, maxX = -1e9f, minY = 1e9f, maxY = -1e9f;
            int valid = 0;

            for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                Vector3 wp = new Vector3(c.x + sx * e.x, c.y + sy * e.y, c.z + sz * e.z);
                Vector3 sp = Camera.main.WorldToScreenPoint(wp);
                if (sp.z <= 0.5f) continue;
                float gx = sp.x;
                float gy = Screen.height - sp.y;
                if (gx < minX) minX = gx;
                if (gx > maxX) maxX = gx;
                if (gy < minY) minY = gy;
                if (gy > maxY) maxY = gy;
                valid++;
            }

            if (valid < 2) return false;

            float pad = 4f;
            float w = Mathf.Max(22f, (maxX - minX) + pad * 2f);
            float h = Mathf.Max(18f, (maxY - minY) + pad * 2f);
            float cx = 0.5f * (minX + maxX);
            float cy = 0.5f * (minY + maxY);

            screenRect = new Rect(cx - w * 0.5f, cy - h * 0.5f, w, h);
            return true;
        }

        private void HandleCommanderRwsControls(CameraSlot activeSlot)
        {
            // 0. Smooth, responsive 360-deg mouse slew for T-14's 12.7mm Kord CRWS (horizontal vector for yaw, pitched for pitch — zero skew!)
            if (CommanderRwsSlot != null && Time.timeScale > 0f && !PlayerInput.Instance.BlockKeyboardInput)
            {
                float fovScale = Mathf.Clamp(activeSlot.CurrentFov / 18.0f, 0.08f, 1.8f);
                float mx = Input.GetAxis("Mouse X");
                float my = Input.GetAxis("Mouse Y");
                if (Mathf.Abs(mx) > 0.0001f || Mathf.Abs(my) > 0.0001f)
                {
                    _rwsWorldYaw = (_rwsWorldYaw + mx * 2.4f * fovScale + 360f) % 360f;
                    _rwsPitch = Mathf.Clamp(_rwsPitch - my * 1.9f * fovScale, -60f, 15f);
                }

                Quaternion yawOnlyRot = Quaternion.Euler(0f, _rwsWorldYaw, 0f);
                Quaternion desiredWorldRot = Quaternion.Euler(_rwsPitch, _rwsWorldYaw, 0f);
                Vector3 horizDir = yawOnlyRot * Vector3.forward;
                Vector3 desiredAimDir = desiredWorldRot * Vector3.forward;

                if (RwsYawPlatform != null && RwsPitchPlatform != null)
                {
                    RwsYawPlatform.transform.rotation = yawOnlyRot;
                    RwsPitchPlatform.transform.localRotation = Quaternion.Euler(_rwsPitch, 0f, 0f);
                    try
                    {
                        RwsYawPlatform.ForceAimVectorNow(horizDir);
                        RwsPitchPlatform.ForceAimVectorNow(desiredAimDir);
                    }
                    catch { }
                }
                else
                {
                    CommanderRwsSlot.transform.rotation = desiredWorldRot;
                    if (CommanderRwsSlot.LinkedNightSight != null)
                    {
                        CommanderRwsSlot.LinkedNightSight.transform.rotation = desiredWorldRot;
                    }
                }
            }
            // 1. Toggle Day TV <-> Monochrome B&W Thermal TVD with 'T' OR 'N' (no Shift/Ctrl) inside RCWS!
            bool shiftHeldRws = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            bool ctrlHeldRws = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            if (!shiftHeldRws && !ctrlHeldRws && !PlayerInput.Instance.BlockKeyboardInput &&
                (Input.GetKeyDown(KeyCode.T) || Input.GetKeyDown(KeyCode.N)))
            {
                Material bwMat = T14MeshAssets.GetMonochromeThermalMaterial();
                if (CommanderRwsSlot != null && CommanderRwsSlot.LinkedNightSight != null)
                {
                    CameraSlot daySlot = CommanderRwsSlot;
                    CameraSlot tvdSlot = CommanderRwsSlot.LinkedNightSight;
                    bool currentlyTvd = (activeSlot == tvdSlot || activeSlot.VisionType == NightVisionType.Thermal);
                    CameraSlot targetSlot = currentlyTvd ? daySlot : tvdSlot;
                    CopyFovIndex(activeSlot, targetSlot, false);
                    targetSlot.SetUsableByWeapon(true);
                    targetSlot.CanToggleFlirPolarity = true;
                    if (!currentlyTvd)
                    {
                        targetSlot.VisionType = NightVisionType.Thermal;
                        targetSlot.OverrideFLIRResolution = true;
                        targetSlot.FLIRWidth = 960;
                        targetSlot.FLIRHeight = 540;
                        if (bwMat != null) targetSlot.FLIRBlitMaterialOverride = bwMat;
                    }
                    if (CameraManager.Instance != null && CameraManagerAttachSlotMethod != null)
                    {
                        try { CameraManagerAttachSlotMethod.Invoke(CameraManager.Instance, new object[] { targetSlot }); } catch { }
                    }
                    try { targetSlot.ForceUpdateFov(); } catch { }
                    if (FLIRCamera.Instance != null)
                    {
                        if (!currentlyTvd)
                        {
                            if (bwMat != null) FLIRCamera.Instance.SetBlitMaterial(bwMat);
                            FLIRCamera.Instance.WidthOverride = 960;
                            FLIRCamera.Instance.HeightOverride = 540;
                            FLIRCamera.Instance.SetPolarity(_rwsBlackHot);
                            FLIRCamera.Instance.enabled = true;
                        }
                        else
                        {
                            FLIRCamera.Instance.enabled = false;
                        }
                    }
                    MelonLogger.Msg("[T14Armata][RWS] Switched sight -> " + (currentlyTvd ? "Day TV" : "B&W Thermal TVD"));
                }
                else
                {
                    _rwsThermalEnabled = !_rwsThermalEnabled;
                    if (_rwsThermalEnabled)
                    {
                        activeSlot.VisionType = NightVisionType.Thermal;
                        activeSlot.OverrideFLIRResolution = true;
                        activeSlot.FLIRWidth = 960;
                        activeSlot.FLIRHeight = 540;
                        activeSlot.CanToggleFlirPolarity = true;
                        if (bwMat != null) activeSlot.FLIRBlitMaterialOverride = bwMat;
                        if (FLIRCamera.Instance != null)
                        {
                            if (bwMat != null) FLIRCamera.Instance.SetBlitMaterial(bwMat);
                            FLIRCamera.Instance.WidthOverride = 960;
                            FLIRCamera.Instance.HeightOverride = 540;
                            FLIRCamera.Instance.SetPolarity(_rwsBlackHot);
                            FLIRCamera.Instance.enabled = true;
                        }
                    }
                    else
                    {
                        activeSlot.VisionType = NightVisionType.None;
                        if (FLIRCamera.Instance != null) FLIRCamera.Instance.enabled = false;
                    }
                }
            }

            // 2. Toggle WHOT <-> BHOT polarity with LCtrl + T while in RWS TVD
            if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && Input.GetKeyDown(KeyCode.T))
            {
                if (activeSlot.VisionType == NightVisionType.Thermal && FLIRCamera.Instance != null)
                {
                    _rwsBlackHot = !_rwsBlackHot;
                    if (CameraSlotPolarityField != null) CameraSlotPolarityField.SetValue(activeSlot, _rwsBlackHot);
                    FLIRCamera.Instance.SetPolarity(_rwsBlackHot);
                }
            }

            // 3. Laser Rangefinder in Commander/RWS TVD with 'E'
            if (Input.GetKeyDown(KeyCode.E) && Camera.main != null)
            {
                RaycastHit hit;
                if (Physics.Raycast(Camera.main.transform.position + Camera.main.transform.forward * 2.5f, Camera.main.transform.forward, out hit, 5000f))
                {
                    RwsLastLasedRange = hit.distance;
                    if (RwsFcs != null)
                    {
                        SetFcsRangeSafe(RwsFcs, Mathf.Clamp(hit.distance, 50f, 3000f));
                    }
                }
            }

            // 4. Fallback firing ONLY if native RoofWeapon is NOT currently selected as ActiveWeapon
            bool nativeRoofSelected = false;
            try
            {
                if (RoofWeapon != null && PlayerInput.Instance != null && PlayerInput.Instance.CurrentPlayerWeapon != null)
                {
                    nativeRoofSelected = (PlayerInput.Instance.CurrentPlayerWeapon.Weapon == RoofWeapon);
                }
            }
            catch { }

            if (nativeRoofSelected && RoofWeapon != null)
            {
                RwsAmmoRemaining = RoofWeapon.CurrentClipRemainingCount;
                StopRwsAudio();
                return;
            }

            bool triggerHeld = !nativeRoofSelected && (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0));
            if (triggerHeld && RwsAmmoRemaining > 0 && !PlayerInput.Instance.BlockKeyboardInput && Camera.main != null)
            {
                StartRwsAudio();
                if (Time.time >= _rwsNextFireTime)
                {
                    _rwsNextFireTime = Time.time + 0.092f;
                    FireRwsRound();
                }
            }
            else
            {
                StopRwsAudio();
            }
        }

        private void FireRwsRound()
        {
            if (RwsAmmoType == null || Camera.main == null || TurretAnchor == null) return;
            RwsAmmoRemaining--;

            try
            {
                Vector3 camPos = Camera.main.transform.position;
                Vector3 camFwd = Camera.main.transform.forward;

                // Spawn cleanly clear of roof RWS pod along aim direction so it never clips our own turret
                Vector3 muzzlePos = TurretAnchor.TransformPoint(RWS_MUZZLE_LOCAL) + camFwd * 0.65f;
                // Compute aim convergence point at 400m (or last lased range) so shots hit dead-center of the RWS '+' crosshair!
                float convDist = (RwsLastLasedRange > 30f && RwsLastLasedRange < 3500f) ? RwsLastLasedRange : 400f;
                Vector3 aimPoint = camPos + camFwd * convDist;
                Vector3 dir = (aimPoint - muzzlePos).normalized;

                // Subtle realistic HMG dispersion (~1.2 mrad)
                dir = (dir + new Vector3(
                    UnityEngine.Random.Range(-0.0012f, 0.0012f),
                    UnityEngine.Random.Range(-0.0012f, 0.0012f),
                    UnityEngine.Random.Range(-0.0012f, 0.0012f))).normalized;

                Vector3 vel = dir * RwsAmmoType.MuzzleVelocity;
                LiveRound round = LiveRoundUtility.GetNewLiveRound(RwsAmmoType);
                if (round != null)
                {
                    round.Info = RwsAmmoType;
                    round.Guided = false;
                    round.UseGravity = true;
                    round.CurrentSpeed = vel.magnitude;
                    round.MaxSpeed = vel.magnitude;
                    round.Shooter = UnitComp;
                    round.transform.position = muzzlePos;
                    round.transform.rotation = Quaternion.LookRotation(dir);
                    if (LiveRoundInitMethod != null)
                    {
                        LiveRoundInitMethod.Invoke(round, new object[] { null, null });
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata][RWS] FireRwsRound warning: " + ex.Message);
            }
        }

        private void UpdateWheelsAndTracks()
        {
            if (_vehicleRb == null) _vehicleRb = GetComponent<Rigidbody>();
            if (_vehicleRb == null) return;

            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            float fwdSpeed = Vector3.Dot(_vehicleRb.velocity, transform.forward);
            float yawRate = Vector3.Dot(_vehicleRb.angularVelocity, transform.up);
            float leftSpeed = fwdSpeed + yawRate * 1.32f;
            float rightSpeed = fwdSpeed - yawRate * 1.32f;

            for (int i = 0; i < _wheelPivots.Count; i++)
            {
                Transform wt = _wheelPivots[i];
                if (wt == null) continue;
                float spd = _wheelIsRight[i] ? rightSpeed : leftSpeed;
                float angle = Mathf.Repeat(_wheelAnglesDeg[i] + (spd / _wheelSpinRadii[i]) * Mathf.Rad2Deg * dt, 360f);
                _wheelAnglesDeg[i] = angle;
                wt.localRotation = Quaternion.Euler(angle, 0f, 0f);
            }

            if (_trackMatLeft != null && Mathf.Abs(leftSpeed) > 0.005f)
            {
                _trackUvLeft = Mathf.Repeat(_trackUvLeft - 1.32f * leftSpeed * dt, 1f);
                _trackMatLeft.SetTextureOffset("_MainTex", new Vector2(_trackUvLeft, 0f));
            }
            if (_trackMatRight != null && Mathf.Abs(rightSpeed) > 0.005f)
            {
                _trackUvRight = Mathf.Repeat(_trackUvRight - 1.32f * rightSpeed * dt, 1f);
                _trackMatRight.SetTextureOffset("_MainTex", new Vector2(_trackUvRight, 0f));
            }
        }

        private void StartRwsAudio()
        {
            if (_rwsAudioPlaying) return;
            _rwsAudioPlaying = true;
            try
            {
                WeaponSystem src = (RoofWeapon != null) ? RoofWeapon : CoaxWeapon;
                if (src != null)
                {
                    if (src.SoundController != null) src.SoundController.StartLoop();
                    else if (src.WeaponSound != null) src.WeaponSound.StartLoop();
                }
            }
            catch { }
        }

        private void StopRwsAudio()
        {
            if (!_rwsAudioPlaying) return;
            _rwsAudioPlaying = false;
            try
            {
                WeaponSystem src = (RoofWeapon != null) ? RoofWeapon : CoaxWeapon;
                if (src != null)
                {
                    if (src.SoundController != null) src.SoundController.StopLoop();
                    else if (src.WeaponSound != null) src.WeaponSound.StopLoop();
                }
            }
            catch { }
        }

        private void UpdateTopAttackAtgmSeeker(CameraSlot active, bool inCommanderRws)
        {
            IsAtgmSelected = false;
            TopAttackLockCandidate = null;
            HasTopAttackLockRect = false;

            if (!T14Config.TopAttackAtgmEnabled.Value) return;
            if (MainWeapon == null || MainWeapon.CurrentAmmoType == null) return;
            AmmoType cur = MainWeapon.CurrentAmmoType;
            bool isAtgm = (cur.Guidance != AmmoType.GuidanceType.Unguided) ||
                          (cur.ShortName == AmmoType.AmmoShortName.Missile);
            if (!isAtgm || inCommanderRws || (active != null && active.IsExterior)) return;

            IsAtgmSelected = true;

            if (!PlayerInput.Instance.BlockKeyboardInput && Input.GetKeyDown(KeyCode.J))
            {
                TopAttackModeEnabled = !TopAttackModeEnabled;
                MelonLogger.Msg("[T14Armata][IR-ATGM] Mode switched -> " +
                    (TopAttackModeEnabled ? "IR TOP-ATTACK [Fire-and-Forget]" : "DIRECT SACLOS [Manual Crosshair]"));
            }

            if (!TopAttackModeEnabled || Camera.main == null) return;

            if (_cachedSceneUnits == null || Time.time - _lastTrackRefreshTime > 3.5f)
            {
                _lastTrackRefreshTime = Time.time;
                _cachedSceneUnits = UnityEngine.Object.FindObjectsOfType<Unit>();
            }

            Unit cand = (TrackedTarget != null && !TrackedTarget.Destroyed)
                ? TrackedTarget
                : FindBestVisibleTargetNearCrosshair(6.0f);

            if (cand != null && cand != UnitComp && !cand.Destroyed)
            {
                TopAttackLockCandidate = cand;
                TopAttackLockDistM = Vector3.Distance(Camera.main.transform.position, GetUnitCenterWorld(cand));
                Rect sr;
                if (TryProjectUnitScreenBounds(cand, out sr))
                {
                    TopAttackLockRect = sr;
                    HasTopAttackLockRect = true;
                }
            }
        }

        private void OnMainWeaponFired(AmmoType ammo, LiveRound round)
        {
            try
            {
                if (round == null || ammo == null) return;
                if (!T14Config.TopAttackAtgmEnabled.Value || !TopAttackModeEnabled) return;
                bool isAtgm = (ammo.Guidance != AmmoType.GuidanceType.Unguided) ||
                              (ammo.ShortName == AmmoType.AmmoShortName.Missile);
                if (!isAtgm) return;

                Unit lockUnit = null;
                Vector3 fallbackPt = transform.position + transform.forward * 800f;
                if (TrackedTarget != null && !TrackedTarget.Destroyed)
                {
                    lockUnit = TrackedTarget;
                    fallbackPt = GetUnitCenterWorld(lockUnit);
                }
                else if (TopAttackLockCandidate != null && !TopAttackLockCandidate.Destroyed)
                {
                    lockUnit = TopAttackLockCandidate;
                    fallbackPt = GetUnitCenterWorld(lockUnit);
                }
                else if (Camera.main != null)
                {
                    Vector3 cp = Camera.main.transform.position;
                    Vector3 cf = Camera.main.transform.forward;
                    RaycastHit hit;
                    if (Physics.Raycast(cp + cf * 3.0f, cf, out hit, 4500f))
                    {
                        fallbackPt = hit.point;
                        Unit hu = CodeUtils.GetParentUnitFollowAware(hit.transform);
                        if (hu != null && hu != UnitComp && !hu.Destroyed) lockUnit = hu;
                    }
                    else
                    {
                        fallbackPt = cp + cf * 1500f;
                    }
                }

                // Detach from manual GuidanceUnit so turret rotation / driving away NEVER steers the FnF missile!
                if (MainWeapon != null && MainWeapon.GuidanceUnit != null && MainWeapon.GuidanceUnit.CurrentMissiles != null)
                {
                    MainWeapon.GuidanceUnit.CurrentMissiles.Remove(round);
                }

                round.Guided = true;
                round.UseGravity = false;
                round.SkipGuidanceLockout = true;
                T14IrTopAttackGuidance.Register(round, UnitComp, lockUnit, fallbackPt);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata][IR-ATGM] Launch hook warning: " + ex.Message);
            }
        }

        private void SyncAtgmGuidanceProxy(CameraSlot active, bool inCommanderRws)
        {
            if (_atgmAimProxy == null) return;
            try
            {
                if (PlayerInput.Instance != null && PlayerInput.Instance.CurrentPlayerUnit == UnitComp &&
                    active != null && !active.IsExterior && !inCommanderRws && Camera.main != null)
                {
                    _atgmAimProxy.position = Camera.main.transform.position;
                    _atgmAimProxy.rotation = Camera.main.transform.rotation;
                }
                else if (GunnerDaySlot != null)
                {
                    _atgmAimProxy.position = GunnerDaySlot.transform.position;
                    _atgmAimProxy.rotation = GunnerDaySlot.transform.rotation;
                }
                else if (GunAnchor != null)
                {
                    _atgmAimProxy.position = GunAnchor.position;
                    _atgmAimProxy.rotation = GunAnchor.rotation;
                }
            }
            catch { }
        }

        private void UpdateThreatHighlights()
        {
            if (UnitComp == null || Camera.main == null) return;

            if (_cachedSceneUnits == null || Time.time - _lastTrackRefreshTime > 3.5f)
            {
                _lastTrackRefreshTime = Time.time;
                _cachedSceneUnits = UnityEngine.Object.FindObjectsOfType<Unit>();
            }

            if (Time.time >= _nextThreatScanTime)
            {
                _nextThreatScanTime = Time.time + 0.12f;
                ActiveThreats.Clear();

                Vector3 myCenter = GetUnitCenterWorld(UnitComp);
                Faction myFaction = UnitComp.Allegiance;

                for (int i = 0; i < _cachedSceneUnits.Length; i++)
                {
                    Unit u = _cachedSceneUnits[i];
                    if (u == null || u == UnitComp || u.Destroyed || u.UnitIncapacitated || !u.gameObject.activeInHierarchy) continue;
                    if (u.Allegiance == myFaction || u.Allegiance == Faction.Neutral) continue;

                    bool isInf = (u is GHPC.Infantry.InfantryUnit);
                    Vector3 enemyPos = GetUnitCenterWorld(u);
                    Vector3 toUs = myCenter - enemyPos;
                    float dist = toUs.magnitude;
                    float maxDist = isInf ? 750f : 2600f;
                    if (dist < 4f || dist > maxDist) continue;

                    bool lockedUs = false;
                    bool aimingUs = false;
                    bool guidingAtgm = false;
                    UnitInfoBroker ib = u.InfoBroker;
                    if (ib != null)
                    {
                        guidingAtgm = ib.IsGuidingMissile;
                        if (ib.CurrentTarget != null && ib.CurrentTarget.Owner == UnitComp)
                        {
                            lockedUs = true;
                        }
                        if (ib.AI != null)
                        {
                            if (!lockedUs && ib.AI.Target != null && ib.AI.Target.Owner == UnitComp)
                            {
                                lockedUs = true;
                            }
                            if (lockedUs && ib.AI.IsAimingAtTarget)
                            {
                                aimingUs = true;
                            }
                        }
                        // Aim-cone check catches turrets/ATGM/infantry pointing at us before/during lock
                        if (!aimingUs)
                        {
                            float headingToUs = Mathf.Atan2(toUs.x, toUs.z) * Mathf.Rad2Deg;
                            float deltaYaw = Mathf.Abs(Mathf.DeltaAngle(ib.AimHeading, headingToUs));
                            float cone = isInf ? 13f : (guidingAtgm ? 12f : 7f);
                            if (deltaYaw <= cone)
                            {
                                aimingUs = true;
                            }
                        }
                    }

                    if (!aimingUs && u.AimablePlatforms != null && u.AimablePlatforms.Length > 0)
                    {
                        Vector3 dirToUs = toUs / dist;
                        float cone = isInf ? 13f : 6.5f;
                        for (int p = 0; p < u.AimablePlatforms.Length; p++)
                        {
                            AimablePlatform ap = u.AimablePlatforms[p];
                            if (ap == null || ap.Transform == null) continue;
                            if (Vector3.Angle(ap.Transform.forward, dirToUs) <= cone)
                            {
                                aimingUs = true;
                                break;
                            }
                        }
                    }

                    if (!lockedUs && !aimingUs) continue;
                    if (!HasLosBetweenUnits(enemyPos + Vector3.up * 0.4f, myCenter, u, UnitComp)) continue;

                    ThreatEntry te = new ThreatEntry();
                    te.TargetUnit = u;
                    te.IsInfantry = isInf;
                    te.IsGuidingAtgm = guidingAtgm && (lockedUs || aimingUs);
                    te.IsLocked = lockedUs;
                    te.DistM = dist;
                    ActiveThreats.Add(te);
                }
            }

            // Refresh screen projections every frame so highlight boxes stay glued to targets
            Transform camT = Camera.main.transform;
            Vector3 camFwdXZ = new Vector3(camT.forward.x, 0f, camT.forward.z);
            if (camFwdXZ.sqrMagnitude < 0.0001f) camFwdXZ = Vector3.forward;
            float camYaw = Mathf.Atan2(camFwdXZ.x, camFwdXZ.z) * Mathf.Rad2Deg;
            Vector3 myPos = transform.position;

            for (int i = 0; i < ActiveThreats.Count; i++)
            {
                ThreatEntry te = ActiveThreats[i];
                if (te.TargetUnit == null || te.TargetUnit.Destroyed || !te.TargetUnit.gameObject.activeInHierarchy)
                {
                    ActiveThreats.RemoveAt(i);
                    i--;
                    continue;
                }
                Vector3 wp = GetUnitCenterWorld(te.TargetUnit);
                Vector3 d = wp - myPos;
                te.DistM = Vector3.Distance(camT.position, wp);
                float bearing = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                te.RelBearingDeg = Mathf.DeltaAngle(camYaw, bearing);

                Rect sr;
                if (TryProjectUnitScreenBounds(te.TargetUnit, out sr) &&
                    sr.xMax > 0f && sr.xMin < Screen.width && sr.yMax > 0f && sr.yMin < Screen.height)
                {
                    te.IsOnScreen = true;
                    te.ScreenRect = sr;
                }
                else
                {
                    te.IsOnScreen = false;
                }
                ActiveThreats[i] = te;
            }
        }

        private static bool HasLosBetweenUnits(Vector3 fromPos, Vector3 toPos, Unit fromUnit, Unit toUnit)
        {
            Vector3 dir = toPos - fromPos;
            float dist = dir.magnitude;
            if (dist < 3f) return true;
            RaycastHit hit;
            if (Physics.Raycast(fromPos, dir / dist, out hit, dist - 2.0f))
            {
                Unit hitU = CodeUtils.GetParentUnitFollowAware(hit.transform);
                return (hitU == fromUnit || hitU == toUnit);
            }
            return true;
        }

        private void HideRackRenderersOnly(GHPC.Weapons.AmmoRack rk)
        {
            if (rk == null) return;
            try
            {
                Renderer[] rrs = rk.GetComponentsInChildren<Renderer>(true);
                for (int ri = 0; ri < rrs.Length; ri++)
                {
                    if (rrs[ri] != null && rrs[ri].enabled) rrs[ri].enabled = false;
                }
                HideAmmoSlotList(rk, AmmoRackVisualSlotsField);
                HideAmmoSlotList(rk, AmmoRackChargeSlotsField);
            }
            catch { }
        }

        private void HookRackHideCallback(GHPC.Weapons.AmmoRack rk)
        {
            if (rk == null || rk.gameObject.name == "T14_Kord_RWS_Rack") return;
            int id = rk.GetInstanceID();
            if (!_hookedRackIds.Add(id)) return;
            GHPC.Weapons.AmmoRack captured = rk;
            Action handler = delegate { HideRackRenderersOnly(captured); };
            rk.AmmoSetupChanged += handler;
            _rackUnsubList.Add(new KeyValuePair<GHPC.Weapons.AmmoRack, Action>(rk, handler));
        }

        private void SyncAnchorsAndWeaponMuzzles()
        {
            // Only manually drive TurretAnchor if fallback mode (not natively parented to _turretBone)
            if (!_turretParentedToBone && _turretBone != null && TurretAnchor != null && _hullAnchor != null)
            {
                Vector3 curTurretLocal = transform.InverseTransformPoint(_turretBone.position);
                if ((curTurretLocal - _turretStartLocalInRoot).sqrMagnitude > 0.36f)
                {
                    TurretAnchor.position = _turretBone.position;
                    TurretAnchor.rotation = _turretBone.rotation * _turretStartRotOffset;
                }
                else
                {
                    Vector3 worldFwd = _turretBone.TransformDirection(_turretInitFwdInBone);
                    Vector3 localFwd = _hullAnchor.InverseTransformDirection(worldFwd);
                    float yaw = Mathf.Atan2(localFwd.x, localFwd.z) * Mathf.Rad2Deg;
                    TurretAnchor.localRotation = Quaternion.Euler(0f, yaw, 0f);
                }
            }

            if (_gunBone != null && GunAnchor != null && TurretAnchor != null)
            {
                Vector3 worldGunFwd = _gunBone.TransformDirection(_gunInitFwdInBone);
                Vector3 localGunDir = TurretAnchor.InverseTransformDirection(worldGunFwd);
                float horiz = Mathf.Sqrt(localGunDir.x * localGunDir.x + localGunDir.z * localGunDir.z);
                float pitch = -Mathf.Atan2(localGunDir.y, Mathf.Max(0.0001f, horiz)) * Mathf.Rad2Deg;
                GunAnchor.localRotation = Quaternion.Euler(pitch, 0f, 0f);

                // Keep 125mm Main Gun muzzle locked to T-14! (Coaxial MG removed per v1.4.5)
                Vector3 mainMuzzleWorld = GunAnchor.TransformPoint(new Vector3(0f, 0f, MUZZLE_LOCAL_Z));
                if (MainWeapon != null && MainWeapon.MuzzleIdentity != null)
                {
                    MainWeapon.MuzzleIdentity.position = mainMuzzleWorld;
                }
            }
        }

        private void LateUpdate()
        {
            if (!_rigReady) return;

            for (int i = 0; i < _hiddenDonorRenderers.Count; i++)
            {
                Renderer r = _hiddenDonorRenderers[i];
                if (r != null && r.enabled) r.enabled = false;
            }

            // Smoothly ghost our sleek 3D T-14 Armata shell & guarantee T-14 interior X-Ray visibility when pressing 'O' or in AAR!
            bool wantXray = false;
            try
            {
                if (AarController.ShowXray)
                {
                    if (AarController.InAar ||
                        (PlayerInput.Instance != null && PlayerInput.Instance.CurrentPlayerUnit == UnitComp))
                    {
                        wantXray = true;
                    }
                }
            }
            catch { }

            if (wantXray != _lastXrayState)
            {
                _lastXrayState = wantXray;
                for (int i = 0; i < _t14Renderers.Count; i++)
                {
                    MeshRenderer mr = _t14Renderers[i];
                    if (mr == null) continue;
                    mr.sharedMaterials = wantXray ? _t14GhostMaterials[i] : _t14NormalMaterials[i];
                    mr.shadowCastingMode = wantXray ? ShadowCastingMode.Off : ShadowCastingMode.On;
                }
                for (int i = 0; i < _t14XrayRenderers.Count; i++)
                {
                    MeshRenderer xr = _t14XrayRenderers[i];
                    if (xr != null) xr.enabled = wantXray;
                }
            }

            SyncAnchorsAndWeaponMuzzles();
            SyncAtgmGuidanceProxy(CameraSlot.ActiveInstance,
                CameraSlot.ActiveInstance != null && CommanderRwsSlot != null &&
                (CameraSlot.ActiveInstance == CommanderRwsSlot || CameraSlot.ActiveInstance == CommanderRwsSlot.LinkedNightSight));

            // Sync rotating CRWS 3D model (yaw) + 12.7mm Kord gun mount (pitch around real #6 trunnion pin)!
            if (_crwsVisualTransform != null && RwsYawPlatform != null)
            {
                _crwsVisualTransform.localRotation = Quaternion.Euler(0f, RwsYawPlatform.transform.localEulerAngles.y, 0f);
            }
            if (_crwsGunVisualTransform != null && RwsPitchPlatform != null)
            {
                _crwsGunVisualTransform.localRotation = Quaternion.Euler(RwsPitchPlatform.transform.localEulerAngles.x, 0f, 0f);
            }

            // Fallback 'G' key smoke trigger (runs in LateUpdate after PlayerInput.Update, only for player-controlled alive T-14!)
            if (_smokeManager != null && Time.time >= _nextFallbackSmokeTime &&
                UnitComp != null && !UnitComp.Destroyed && !UnitComp.UnitIncapacitated &&
                PlayerInput.Instance != null && PlayerInput.Instance.CurrentPlayerUnit == UnitComp &&
                !PlayerInput.Instance.BlockKeyboardInput &&
                !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl) &&
                !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift) &&
                !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt) &&
                Input.GetKeyDown(KeyCode.G))
            {
                try
                {
                    float tb = (SmokeTriggerBlockField != null) ? (float)SmokeTriggerBlockField.GetValue(_smokeManager) : 0f;
                    bool hasRounds = _smokeManager.SalvoHasRoundsAvailable(0) || _smokeManager.SalvoHasRoundsAvailable(1);
                    if (tb <= 0.01f && hasRounds)
                    {
                        if (_cachedDonorSmokePrefab != null && ObjectPoolManager.Instance != null)
                        {
                            ObjectPoolManager.Instance.Register(_cachedDonorSmokePrefab, 24);
                        }
                        _nextFallbackSmokeTime = Time.time + 0.55f;
                        _smokeManager.FireSmokes(-1, true, true);
                        MelonLogger.Msg("[T14Armata][Smoke] Fired smoke salvo via 'G' key.");
                    }
                }
                catch (Exception ex)
                {
                    MelonLogger.Warning("[T14Armata][Smoke] Fallback trigger warning: " + ex.Message);
                }
            }

            // Sync detached kinematic armor & crew capsule holders
            if (_armorHullHolder != null && _hullAnchor != null)
            {
                _armorHullHolder.position = _hullAnchor.position;
                _armorHullHolder.rotation = _hullAnchor.rotation;
                _armorHullHolder.localScale = _hullAnchor.lossyScale;
            }
            if (_armorTurretHolder != null && TurretAnchor != null)
            {
                _armorTurretHolder.position = TurretAnchor.position;
                _armorTurretHolder.rotation = TurretAnchor.rotation;
                _armorTurretHolder.localScale = TurretAnchor.lossyScale;
            }
            if (_armorGunHolder != null && GunAnchor != null)
            {
                _armorGunHolder.position = GunAnchor.position;
                _armorGunHolder.rotation = GunAnchor.rotation;
                _armorGunHolder.localScale = GunAnchor.lossyScale;
            }
        }

        private static bool IsHumanOrInternalArmor(string armorName, ArmorCodexScriptable codex)
        {
            string n = (armorName != null ? armorName : "").ToLowerInvariant();
            string ct = (codex != null && codex.ArmorType != null && codex.ArmorType.Name != null)
                ? codex.ArmorType.Name.ToLowerInvariant()
                : "";

            if (ct.IndexOf("human") >= 0 || ct.IndexOf("flesh") >= 0 || ct.IndexOf("bone") >= 0) return true;
            if (n.IndexOf("driver") >= 0 || n.IndexOf("gunner") >= 0 || n.IndexOf("commander") >= 0 || n.IndexOf("loader") >= 0) return true;
            if (n.IndexOf("flesh") >= 0 || n.IndexOf("bone") >= 0 || n.IndexOf("skull") >= 0 || n.IndexOf("torso") >= 0) return true;
            if (n.IndexOf("engine") >= 0 || n.IndexOf("trans") >= 0 || n.IndexOf("fuel") >= 0 || n.IndexOf("ammo") >= 0) return true;
            if (n.IndexOf("breech") >= 0 || n.IndexOf("barrel") >= 0 || n.IndexOf("gun") >= 0 || n.IndexOf("optic") >= 0) return true;
            if (n.IndexOf("track") >= 0 || n.IndexOf("wheel") >= 0 || n.IndexOf("axle") >= 0 || n.IndexOf("radiator") >= 0) return true;
            return false;
        }

        private bool IsCriticalVehicleNode(Transform t)
        {
            if (t == null) return true;
            if (t == transform || t == _turretBone || t == _gunBone) return true;
            if (_turretBone != null && _turretBone.IsChildOf(t)) return true;
            if (_gunBone != null && _gunBone.IsChildOf(t)) return true;
            if (t.GetComponentInChildren<AimablePlatform>(true) != null) return true;
            if (t.GetComponentInChildren<FireControlSystem>(true) != null) return true;
            if (t.GetComponentInChildren<WeaponSystem>(true) != null) return true;
            if (t.GetComponentInChildren<CameraSlot>(true) != null) return true;
            return false;
        }

        private static bool TryComputeLocalBounds(Transform root, Transform space, out Vector3 minLocal, out Vector3 maxLocal)
        {
            minLocal = new Vector3(1e9f, 1e9f, 1e9f);
            maxLocal = new Vector3(-1e9f, -1e9f, -1e9f);
            bool any = false;

            Collider[] cols = root.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < cols.Length; i++)
            {
                Collider c = cols[i];
                if (c == null) continue;
                Bounds b = c.bounds;
                if (b.size.sqrMagnitude < 1e-6f) continue;
                EncapsulateWorldBoundsInSpace(b, space, ref minLocal, ref maxLocal);
                any = true;
            }

            SkinnedMeshRenderer[] smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            for (int i = 0; i < smrs.Length; i++)
            {
                SkinnedMeshRenderer smr = smrs[i];
                if (smr == null) continue;
                Bounds lb = smr.localBounds;
                if (lb.size.sqrMagnitude < 1e-6f && smr.sharedMesh != null) lb = smr.sharedMesh.bounds;
                if (lb.size.sqrMagnitude < 1e-6f) continue;
                Transform refTr = (smr.rootBone != null) ? smr.rootBone : smr.transform;
                EncapsulateLocalBoundsInSpace(lb, refTr, space, ref minLocal, ref maxLocal);
                any = true;
            }

            MeshFilter[] mfs = root.GetComponentsInChildren<MeshFilter>(true);
            for (int i = 0; i < mfs.Length; i++)
            {
                MeshFilter mf = mfs[i];
                if (mf == null || mf.sharedMesh == null) continue;
                Bounds lb = mf.sharedMesh.bounds;
                if (lb.size.sqrMagnitude < 1e-6f) continue;
                EncapsulateLocalBoundsInSpace(lb, mf.transform, space, ref minLocal, ref maxLocal);
                any = true;
            }

            return any;
        }

        private static void EncapsulateWorldBoundsInSpace(Bounds wb, Transform space, ref Vector3 minL, ref Vector3 maxL)
        {
            Vector3 c = wb.center;
            Vector3 e = wb.extents;
            for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                Vector3 wp = new Vector3(c.x + sx * e.x, c.y + sy * e.y, c.z + sz * e.z);
                Vector3 lp = space.InverseTransformPoint(wp);
                minL = Vector3.Min(minL, lp);
                maxL = Vector3.Max(maxL, lp);
            }
        }

        private static void EncapsulateLocalBoundsInSpace(Bounds lb, Transform src, Transform space, ref Vector3 minL, ref Vector3 maxL)
        {
            Vector3 c = lb.center;
            Vector3 e = lb.extents;
            for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                Vector3 wp = src.TransformPoint(new Vector3(c.x + sx * e.x, c.y + sy * e.y, c.z + sz * e.z));
                Vector3 lp = space.InverseTransformPoint(wp);
                minL = Vector3.Min(minL, lp);
                maxL = Vector3.Max(maxL, lp);
            }
        }

        private static bool TryComputeColliderBoundsOnly(Transform root, Transform space, out Vector3 minLocal, out Vector3 maxLocal)
        {
            minLocal = new Vector3(1e9f, 1e9f, 1e9f);
            maxLocal = new Vector3(-1e9f, -1e9f, -1e9f);
            bool any = false;

            Collider[] cols = root.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < cols.Length; i++)
            {
                Collider c = cols[i];
                if (c == null) continue;
                Bounds b = c.bounds;
                if (b.size.sqrMagnitude < 1e-6f) continue;
                EncapsulateWorldBoundsInSpace(b, space, ref minLocal, ref maxLocal);
                any = true;
            }
            return any;
        }

        private bool RelocateCrewMemberIntoCapsule(CrewManager.CrewMember cm, float targetX, float targetMinY, float targetZ, string roleLabel)
        {
            if (cm == null || _armorHullHolder == null) return false;

            List<Transform> targets = new List<Transform>();
            if (cm.AutoBoneRig != null)
            {
                if (cm.AutoBoneRig.CharacterRoot != null && !IsCriticalVehicleNode(cm.AutoBoneRig.CharacterRoot.transform))
                    targets.Add(cm.AutoBoneRig.CharacterRoot.transform);
                if (cm.AutoBoneRig.ZonesRoot != null && !IsCriticalVehicleNode(cm.AutoBoneRig.ZonesRoot.transform))
                    targets.Add(cm.AutoBoneRig.ZonesRoot.transform);
            }
            if (targets.Count == 0 && cm.BodyPartRegistry != null && !IsCriticalVehicleNode(cm.BodyPartRegistry.transform))
            {
                targets.Add(cm.BodyPartRegistry.transform);
            }
            if (targets.Count == 0) return false;

            List<Transform> rootsToMove = new List<Transform>();
            for (int i = 0; i < targets.Count; i++)
            {
                Transform ti = targets[i];
                bool coveredByOther = false;
                for (int j = 0; j < targets.Count; j++)
                {
                    if (i == j) continue;
                    if (ti == targets[j]) { if (j < i) coveredByOther = true; continue; }
                    if (ti.IsChildOf(targets[j])) { coveredByOther = true; break; }
                }
                if (!coveredByOther) rootsToMove.Add(ti);
            }

            GameObject seatGo = new GameObject("T14_CrewSeat_" + roleLabel);
            seatGo.transform.SetParent(_armorHullHolder, false);
            seatGo.transform.localPosition = Vector3.zero;
            seatGo.transform.localRotation = Quaternion.identity;
            seatGo.transform.localScale = Vector3.one;

            Vector3 combinedMin = new Vector3(1e9f, 1e9f, 1e9f);
            Vector3 combinedMax = new Vector3(-1e9f, -1e9f, -1e9f);
            bool hasBounds = false;

            for (int i = 0; i < rootsToMove.Count; i++)
            {
                Transform tr = rootsToMove[i];
                LateFollow lf = tr.GetComponent<LateFollow>();
                if (lf != null) lf.enabled = false;

                tr.SetParent(seatGo.transform, true);

                Vector3 fwdInHull = _armorHullHolder.InverseTransformDirection(tr.forward);
                fwdInHull.y = 0f;
                if (fwdInHull.sqrMagnitude > 0.01f)
                {
                    float yawErr = Mathf.Atan2(fwdInHull.x, fwdInHull.z) * Mathf.Rad2Deg;
                    tr.RotateAround(tr.position, _armorHullHolder.up, -yawErr);
                }

                // Prefer REAL Collider bounds over T-pose SkinnedMeshRenderer bounds so hitboxes sit cleanly inside the hull tub!
                Vector3 mn, mx;
                if (TryComputeColliderBoundsOnly(tr, _armorHullHolder, out mn, out mx) ||
                    TryComputeLocalBounds(tr, _armorHullHolder, out mn, out mx))
                {
                    combinedMin = Vector3.Min(combinedMin, mn);
                    combinedMax = Vector3.Max(combinedMax, mx);
                    hasBounds = true;
                }
            }

            if (!hasBounds) return false;

            // Match ALL 3 crew members to identical realistic adult scale (0.94x) and seat boots cleanly on capsule floor!
            float fitScale = 0.94f;
            seatGo.transform.localScale = Vector3.one * fitScale;
            combinedMin *= fitScale;
            combinedMax *= fitScale;

            // Measure actual foot/toe/ankle bone lowest Y & pelvis center if present so visual boots rest right on the hull floor
            float visFootY = combinedMin.y;
            float visCenterX = 0.5f * (combinedMin.x + combinedMax.x);
            float visCenterZ = 0.5f * (combinedMin.z + combinedMax.z);
            bool usedBones = false;
            try
            {
                float bFootMinY = 1e9f;
                float bHeadMaxY = -1e9f;
                float hipX = 0f, hipZ = 0f;
                bool hasHip = false;
                for (int i = 0; i < rootsToMove.Count; i++)
                {
                    Transform[] bones = rootsToMove[i].GetComponentsInChildren<Transform>(true);
                    for (int bi = 0; bi < bones.Length; bi++)
                    {
                        Transform bt = bones[bi];
                        if (bt == null) continue;
                        string bn = bt.name.ToLowerInvariant();
                        Vector3 lp = _armorHullHolder.InverseTransformPoint(bt.position);
                        if (bn.IndexOf("foot") >= 0 || bn.IndexOf("toe") >= 0 || bn.IndexOf("ankle") >= 0)
                        {
                            if (lp.y < bFootMinY) bFootMinY = lp.y;
                        }
                        if (bn.IndexOf("head") >= 0 || bn.IndexOf("skull") >= 0)
                        {
                            if (lp.y > bHeadMaxY) bHeadMaxY = lp.y;
                        }
                        if (!hasHip && (bn.IndexOf("hip") >= 0 || bn.IndexOf("pelvis") >= 0))
                        {
                            hipX = lp.x; hipZ = lp.z; hasHip = true;
                        }
                    }
                }
                if (bFootMinY < 1e8f && bHeadMaxY > bFootMinY + 0.35f)
                {
                    visFootY = bFootMinY;
                    if (hasHip) { visCenterX = hipX; visCenterZ = hipZ; }
                    usedBones = true;
                }
            }
            catch { }

            float curCenterX = visCenterX;
            float curCenterZ = visCenterZ;
            float curMinY = visFootY;

            // If Gunner/Commander didn't expose named foot bones, compensate for donor's floating upright basket offset (~0.34m)
            float desiredMinY = targetMinY;
            if (!usedBones && roleLabel != "Driver")
            {
                desiredMinY = targetMinY - 0.34f;
            }

            Vector3 localDelta = new Vector3(targetX - curCenterX, desiredMinY - curMinY, targetZ - curCenterZ);
            seatGo.transform.localPosition = localDelta;

            Vector3 finalMin = combinedMin + localDelta;
            Vector3 finalMax = combinedMax + localDelta;
            MelonLogger.Msg(string.Format(
                "[T14Armata] Seated {0} inside hull capsule (scale={1:F2}, bones={2}): target=({3:F2},{4:F2},{5:F2}) colY=[{6:F2},{7:F2}]",
                roleLabel, fitScale, usedBones, targetX, desiredMinY, targetZ, finalMin.y, finalMax.y));
            return true;
        }

        private Transform CreateKinematicArmorHolder(Transform parent, string name, Transform matchTarget)
        {
            GameObject go = new GameObject(name);
            go.SetActive(false);
            go.transform.SetParent(parent, false);
            if (matchTarget != null)
            {
                go.transform.position = matchTarget.position;
                go.transform.rotation = matchTarget.rotation;
                go.transform.localScale = matchTarget.lossyScale;
            }
            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.detectCollisions = true;

            try
            {
                LateFollow lf = go.AddComponent<LateFollow>();
                lf.FollowTarget = matchTarget;
                lf.ForceToRoot = false;
                lf.SuppressWarnings = true;
                lf.enabled = false;
                if (LateFollowParentUnitField != null && UnitComp != null)
                {
                    LateFollowParentUnitField.SetValue(lf, UnitComp);
                }
            }
            catch { }

            go.SetActive(true);
            return go.transform;
        }

        private void SetupUnmannedTurretAndArmor()
        {
            List<Transform> roots = CollectAllVehicleRoots();
            ArmorCodexScriptable compositeCodex = null;
            ArmorCodexScriptable steelCodex = null;
            ArmorCodexScriptable eraCodex = null;
            int donorArmorLayer = -1;
            string donorArmorTag = "Untagged";
            bool donorIsTrigger = false;

            if (ActivePlayerT14 == this)
            {
                ActivePlayerT14 = null;
                UnitBoundsCache.Clear();
            }
            if (_armorRigRoot != null) UnityEngine.Object.Destroy(_armorRigRoot);
            _armorRigRoot = new GameObject("T14_ArmorRig_" + gameObject.GetInstanceID());
            _armorHullHolder = CreateKinematicArmorHolder(_armorRigRoot.transform, "T14_ArmorHullHolder", _hullAnchor);
            _armorTurretHolder = CreateKinematicArmorHolder(_armorRigRoot.transform, "T14_ArmorTurretHolder", TurretAnchor);
            _armorGunHolder = CreateKinematicArmorHolder(_armorRigRoot.transform, "T14_ArmorGunHolder", GunAnchor);

            // 1. Seat ALL 3 crew members mathematically INSIDE the T-14 front armored crew capsule!
            int relocatedCrew = 0;
            HashSet<int> crewAarIds = new HashSet<int>();
            CrewManager crewMgr = GetComponentInChildren<CrewManager>(true);
            if (crewMgr != null && crewMgr.CrewMembers != null && _armorHullHolder != null)
            {
                for (int i = 0; i < crewMgr.CrewMembers.Length; i++)
                {
                    CrewManager.CrewMember cm = crewMgr.CrewMembers[i];
                    if (cm == null) continue;
                    if (cm.AllAarVisuals != null)
                    {
                        for (int a = 0; a < cm.AllAarVisuals.Length; a++)
                        {
                            if (cm.AllAarVisuals[a] != null) crewAarIds.Add(cm.AllAarVisuals[a].GetInstanceID());
                        }
                    }

                    if (cm.Position == CrewPosition.Gunner)
                    {
                        if (RelocateCrewMemberIntoCapsule(cm, -0.60f, 0.58f, 1.80f, "Gunner")) relocatedCrew++;
                    }
                    else if (cm.Position == CrewPosition.Commander)
                    {
                        if (RelocateCrewMemberIntoCapsule(cm, 0.60f, 0.58f, 1.80f, "Commander")) relocatedCrew++;
                    }
                    else if (cm.Position == CrewPosition.Driver)
                    {
                        if (RelocateCrewMemberIntoCapsule(cm, 0.00f, 0.58f, 1.94f, "Driver")) relocatedCrew++;
                    }
                }
            }
            _lastCrewAarIds.Clear();
            foreach (int cid in crewAarIds) _lastCrewAarIds.Add(cid);

            // 2. Retire misaligned donor T-80B exterior armor/ERA colliders AND ALL old T-80B interior X-Ray/ammo/seat/monitor visuals!
            int retiredDonorArmor = 0;
            int retiredDonorXray = StripDonorInteriorAndAmmoVisuals(roots, crewAarIds);
            for (int r = 0; r < roots.Count; r++)
            {
                Transform root = roots[r];
                if (root == null) continue;

                UniformArmor[] uniforms = root.GetComponentsInChildren<UniformArmor>(true);
                for (int i = 0; i < uniforms.Length; i++)
                {
                    UniformArmor ua = uniforms[i];
                    if (ua == null) continue;
                    if (IsOurVisualNode(ua.transform)) continue;
                    if (_armorRigRoot != null && ua.transform.IsChildOf(_armorRigRoot.transform)) continue;

                    if (ua.ArmorType != null && ua.ArmorType.ArmorType != null)
                    {
                        string an = (ua.ArmorType.ArmorType.Name != null) ? ua.ArmorType.ArmorType.Name.ToLowerInvariant() : "";
                        if (eraCodex == null && (ua.IsEra || an.IndexOf("era") >= 0 || an.IndexOf("kontakt") >= 0)) eraCodex = ua.ArmorType;
                        if (compositeCodex == null && (an.IndexOf("composite") >= 0 || an.IndexOf("textolite") >= 0 || an.IndexOf("kvartz") >= 0)) compositeCodex = ua.ArmorType;
                        if (steelCodex == null && (an.IndexOf("steel") >= 0 || an.IndexOf("rha") >= 0 || an.IndexOf("cast") >= 0)) steelCodex = ua.ArmorType;
                    }

                    if (IsHumanOrInternalArmor(ua.Name, ua.ArmorType)) continue;
                    if (ua.GetComponentInParent<BodyPartComponentRegistry>() != null) continue;

                    Collider[] cols = ua.GetComponents<Collider>();
                    if (donorArmorLayer < 0 && cols.Length > 0)
                    {
                        donorArmorLayer = ua.gameObject.layer;
                        donorArmorTag = ua.gameObject.tag;
                        donorIsTrigger = cols[0].isTrigger;
                    }

                    for (int c = 0; c < cols.Length; c++) cols[c].enabled = false;
                    ua.enabled = false;
                    retiredDonorArmor++;
                }

                VariableArmor[] vars = root.GetComponentsInChildren<VariableArmor>(true);
                for (int i = 0; i < vars.Length; i++)
                {
                    VariableArmor va = vars[i];
                    if (va == null) continue;
                    if (IsOurVisualNode(va.transform)) continue;
                    if (_armorRigRoot != null && va.transform.IsChildOf(_armorRigRoot.transform)) continue;

                    if (va.ArmorType != null && va.ArmorType.ArmorType != null)
                    {
                        string an = (va.ArmorType.ArmorType.Name != null) ? va.ArmorType.ArmorType.Name.ToLowerInvariant() : "";
                        if (compositeCodex == null && (an.IndexOf("composite") >= 0 || an.IndexOf("kvartz") >= 0)) compositeCodex = va.ArmorType;
                        if (steelCodex == null && (an.IndexOf("steel") >= 0 || an.IndexOf("rha") >= 0 || an.IndexOf("cast") >= 0)) steelCodex = va.ArmorType;
                    }

                    if (IsHumanOrInternalArmor(va.Name, va.ArmorType)) continue;
                    if (va.GetComponentInParent<BodyPartComponentRegistry>() != null) continue;

                    Collider[] cols = va.GetComponents<Collider>();
                    if (donorArmorLayer < 0 && cols.Length > 0)
                    {
                        donorArmorLayer = va.gameObject.layer;
                        donorArmorTag = va.gameObject.tag;
                        donorIsTrigger = cols[0].isTrigger;
                    }

                    for (int c = 0; c < cols.Length; c++) cols[c].enabled = false;
                    va.enabled = false;
                    retiredDonorArmor++;
                }
            }

            // Reposition functional donor engine/transmission/radiator hitzones safely into T-14's rear powerpack bay
            RelocateFunctionalDamageZones();

            if (compositeCodex == null) compositeCodex = steelCodex;
            if (eraCodex == null) eraCodex = compositeCodex;

            if (donorArmorLayer < 0)
            {
                donorArmorLayer = LayerMask.NameToLayer("Raycast Only");
                if (donorArmorLayer < 0) donorArmorLayer = 8;
            }

            // 3. Build 32 PRECISION-PLANNED T-14 Armata composite armor & Malachit ERA hitboxes
            float mult = Mathf.Clamp(T14Config.ArmorMultiplier.Value, 0.5f, 2.5f);
            int createdPlates = 0;

            if (_armorHullHolder != null)
            {
                // Front hull armor modeled directly from hull.t14mesh (v1.7.1: 7 exact ERA blocks + recessed cheek wings + matched-width upper sponsons)
                CreateArmorPlate(_armorHullHolder, "T-14 Composite Upper Deck", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.006f, 1.474f, 2.377f), new Vector3(2.050f, 0.080f, 1.045f), new Vector3(9.0f, 0f, 0f),
                    680f * mult, 860f * mult, false, false, false);
                CreateArmorPlate(_armorHullHolder, "T-14 Front Left Upper Sponson", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-1.245f, 1.370f, 3.200f), new Vector3(0.600f, 0.085f, 0.520f), new Vector3(9.9f, 0f, 0f),
                    190f * mult, 320f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Front Right Upper Sponson", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(1.260f, 1.370f, 3.200f), new Vector3(0.600f, 0.085f, 0.520f), new Vector3(9.9f, 0f, 0f),
                    190f * mult, 320f * mult, false, false, true);
                createdPlates += 3;

                // Front raised composite glacis backing plate directly under the 7 Malachit ERA blocks (+23.7 deg)
                CreateArmorPlate(_armorHullHolder, "T-14 Composite Upper Glacis", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.006f, 1.155f, 3.410f), new Vector3(1.940f, 0.160f, 0.860f), new Vector3(23.7f, 0f, 0f),
                    750f * mult, 950f * mult, false, false, false);
                // Front armored nose beak lip connecting upper & lower glacis along tow shackle ridge
                CreateArmorPlate(_armorHullHolder, "T-14 Front Nose Beak Lip", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(0.006f, 1.045f, 3.868f), new Vector3(1.940f, 0.080f, 0.130f), new Vector3(24.0f, 0f, 0f),
                    450f * mult, 600f * mult, false, false, false);
                // Lower glacis sloping forward/up (-30.7 deg in Unity = front tilts UP toward +Y to meet nose beak)
                CreateArmorPlate(_armorHullHolder, "T-14 Composite Lower Glacis", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.006f, 0.825f, 3.550f), new Vector3(1.940f, 0.160f, 0.820f), new Vector3(-30.7f, 0f, 0f),
                    420f * mult, 580f * mult, false, false, false);
                // Angled under-nose belly skid plate meeting Hull Belly floor
                CreateArmorPlate(_armorHullHolder, "T-14 Composite Belly Nose", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.006f, 0.595f, 3.140f), new Vector3(1.880f, 0.100f, 0.540f), new Vector3(-31.5f, 0f, 0f),
                    160f * mult, 220f * mult, false, false, true);
                // Outer beveled front hull cheek wings recessed deeply inward along surface normal (0 corner protrusion!)
                CreateArmorPlate(_armorHullHolder, "T-14 Front Left Cheek Wing", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-1.245f, 1.202f, 3.660f), new Vector3(0.600f, 0.120f, 0.420f), new Vector3(25.4f, 0f, 0f),
                    520f * mult, 720f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Front Right Cheek Wing", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(1.260f, 1.202f, 3.660f), new Vector3(0.600f, 0.120f, 0.420f), new Vector3(25.4f, 0f, 0f),
                    520f * mult, 720f * mult, false, false, true);
                createdPlates += 6;

                // 7 exact Malachit Front ERA blocks matched to hull.t14mesh seams (X=[-0.917..+0.933], Z=[3.065..3.829], Y=[1.076..1.412])
                float[] frontEraX = new float[] { -0.782f, -0.514f, -0.251f, 0.011f, 0.271f, 0.533f, 0.799f };
                float[] frontEraW = new float[] {  0.256f,  0.252f,  0.252f, 0.252f, 0.252f, 0.252f, 0.256f };
                for (int i = 0; i < frontEraX.Length; i++)
                {
                    CreateArmorPlate(_armorHullHolder, "Malachit Front ERA #" + (i + 1), donorArmorLayer, donorArmorTag, donorIsTrigger, eraCodex,
                        new Vector3(frontEraX[i], 1.267f, 3.457f), new Vector3(frontEraW[i], 0.06f, 0.835f), new Vector3(23.7f, 0f, 0f),
                        260f * mult, 550f * mult, true, false, false);
                    createdPlates++;
                }

                // Contoured inner hull tub sides positioned strictly INSIDE right before the tracks (Left track X=[-1.588,-1.032], Right=[1.053,1.607])
                CreateArmorPlate(_armorHullHolder, "T-14 Left Hull Side (Main Upper)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-1.000f, 1.274f, -0.128f), new Vector3(0.070f, 0.650f, 4.286f), Vector3.zero,
                    140f * mult, 220f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Right Hull Side (Main Upper)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(1.011f, 1.274f, -0.128f), new Vector3(0.070f, 0.650f, 4.286f), Vector3.zero,
                    140f * mult, 220f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Left Hull Side (Main Lower Sloped)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-0.960f, 0.703f, -0.128f), new Vector3(0.070f, 0.496f, 4.286f), new Vector3(0f, 0f, -10.1f),
                    120f * mult, 180f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Right Hull Side (Main Lower Sloped)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.971f, 0.703f, -0.128f), new Vector3(0.070f, 0.496f, 4.286f), new Vector3(0f, 0f, 10.1f),
                    120f * mult, 180f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Left Hull Side (Rear Upper)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-1.000f, 1.312f, -3.190f), new Vector3(0.070f, 0.576f, 1.840f), Vector3.zero,
                    100f * mult, 160f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Right Hull Side (Rear Upper)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(1.011f, 1.312f, -3.190f), new Vector3(0.070f, 0.576f, 1.840f), Vector3.zero,
                    100f * mult, 160f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Left Hull Side (Rear Lower)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-0.922f, 0.751f, -3.095f), new Vector3(0.070f, 0.546f, 1.650f), Vector3.zero,
                    90f * mult, 140f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Right Hull Side (Rear Lower)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.934f, 0.751f, -3.095f), new Vector3(0.070f, 0.546f, 1.650f), Vector3.zero,
                    90f * mult, 140f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Left Hull Side (Front Upper)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-1.000f, 1.195f, 2.570f), new Vector3(0.070f, 0.495f, 1.110f), Vector3.zero,
                    140f * mult, 220f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Right Hull Side (Front Upper)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(1.011f, 1.195f, 2.570f), new Vector3(0.070f, 0.495f, 1.110f), Vector3.zero,
                    140f * mult, 220f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Left Hull Side (Front Lower Sloped)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-0.960f, 0.703f, 2.545f), new Vector3(0.070f, 0.496f, 1.070f), new Vector3(0f, 0f, -10.1f),
                    120f * mult, 180f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Right Hull Side (Front Lower Sloped)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.971f, 0.703f, 2.545f), new Vector3(0.070f, 0.496f, 1.070f), new Vector3(0f, 0f, 10.1f),
                    120f * mult, 180f * mult, false, false, true);
                // Single extruded triangular wedge plate per side closing the entire front bow gap seamlessly (0 gap between upper/lower!)
                Vector2[] bowTriZY = new Vector2[] {
                    new Vector2(3.000f, 0.455f), // rear-bottom (meets Front Lower Sloped & Hull Belly)
                    new Vector2(3.880f, 1.045f), // nose beak tip (meets Upper/Lower Glacis & Nose Beak Lip)
                    new Vector2(3.070f, 1.443f)  // rear-top (meets Front Upper & Upper Glacis)
                };
                CreateTriangularWedgeArmorPlate(_armorHullHolder, "T-14 Left Hull Side (Front Bow)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    -1.000f, 0.070f, bowTriZY, 140f * mult, 220f * mult, false, false, true);
                CreateTriangularWedgeArmorPlate(_armorHullHolder, "T-14 Right Hull Side (Front Bow)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    1.011f, 0.070f, bowTriZY, 140f * mult, 220f * mult, false, false, true);
                createdPlates += 14;

                // 10th front-most side ERA block on each corner (vertical front/back faces Z=[3.40..3.90], Y=[0.87..1.31], zero overhang!)
                CreateArmorPlate(_armorHullHolder, "Malachit Left Side ERA #0 (Front Corner)", donorArmorLayer, donorArmorTag, donorIsTrigger, eraCodex,
                    new Vector3(-1.718f, 1.09f, 3.648f), new Vector3(0.216f, 0.44f, 0.50f), Vector3.zero,
                    200f * mult, 600f * mult, true, false, true);
                CreateArmorPlate(_armorHullHolder, "Malachit Right Side ERA #0 (Front Corner)", donorArmorLayer, donorArmorTag, donorIsTrigger, eraCodex,
                    new Vector3(1.718f, 1.09f, 3.648f), new Vector3(0.216f, 0.44f, 0.50f), Vector3.zero,
                    200f * mult, 600f * mult, true, false, true);
                createdPlates += 2;

                // 9 precision-fitted Malachit Side ERA tiles per side measured directly from hull.t14mesh (tex=5 seams!)
                // Outer face X=+-1.814, inner face X=+-1.622, Y=[0.848..1.516], Z=[-1.269..3.400]
                float[] sideEraCZ = new float[] { 3.139f, 2.613f, 2.094f, 1.588f, 1.074f, 0.556f, 0.034f, -0.488f, -1.009f };
                float[] sideEraLZ = new float[] { 0.522f, 0.526f, 0.506f, 0.503f, 0.514f, 0.522f, 0.521f, 0.523f, 0.520f };
                float[] sideEraCY = new float[] { 1.183f, 1.186f, 1.186f, 1.187f, 1.160f, 1.160f, 1.160f, 1.160f, 1.160f };
                float[] sideEraHY = new float[] { 0.648f, 0.655f, 0.656f, 0.658f, 0.624f, 0.624f, 0.624f, 0.624f, 0.624f };
                float[] sideEraX  = new float[] { 1.754f, 1.718f, 1.718f, 1.718f, 1.718f, 1.718f, 1.718f, 1.718f, 1.718f };
                float[] sideEraTX = new float[] { 0.120f, 0.192f, 0.192f, 0.192f, 0.192f, 0.192f, 0.192f, 0.192f, 0.192f };
                for (int i = 0; i < sideEraCZ.Length; i++)
                {
                    string lbl = (i == 0) ? "#1 (Front)" : ("#" + (i + 1));
                    CreateArmorPlate(_armorHullHolder, "Malachit Left Side ERA " + lbl, donorArmorLayer, donorArmorTag, donorIsTrigger, eraCodex,
                        new Vector3(-sideEraX[i], sideEraCY[i], sideEraCZ[i]), new Vector3(sideEraTX[i], sideEraHY[i], sideEraLZ[i]), Vector3.zero,
                        200f * mult, 600f * mult, true, false, true);
                    CreateArmorPlate(_armorHullHolder, "Malachit Right Side ERA " + lbl, donorArmorLayer, donorArmorTag, donorIsTrigger, eraCodex,
                        new Vector3(sideEraX[i], sideEraCY[i], sideEraCZ[i]), new Vector3(sideEraTX[i], sideEraHY[i], sideEraLZ[i]), Vector3.zero,
                        200f * mult, 600f * mult, true, false, true);
                    createdPlates += 2;
                }

                // Rear Slat Armor matched to hull.t14mesh (trimmed cleanly inside slat cage underside)
                CreateArmorPlate(_armorHullHolder, "T-14 Left Rear Slat Armor", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-1.82f, 1.32f, -2.90f), new Vector3(0.12f, 0.68f, 2.75f), Vector3.zero,
                    25f * mult, 280f * mult, false, true, false);
                CreateArmorPlate(_armorHullHolder, "T-14 Right Rear Slat Armor", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(1.82f, 1.32f, -2.90f), new Vector3(0.12f, 0.68f, 2.75f), Vector3.zero,
                    25f * mult, 280f * mult, false, true, false);
                createdPlates += 2;

                // Roofs, curved 3-strip rear hull, belly & bulkhead sized strictly to inner hull body width before the tracks (1.90..2.06m)
                CreateArmorPlate(_armorHullHolder, "T-14 Crew Capsule Roof (Malachit)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.006f, 1.560f, 1.232f), new Vector3(2.055f, 0.080f, 1.248f), Vector3.zero,
                    120f * mult, 220f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Engine Deck Roof", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(0.006f, 1.560f, -1.764f), new Vector3(2.055f, 0.080f, 4.744f), Vector3.zero,
                    60f * mult, 90f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Hull Rear Upper Lip", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(0.006f, 1.638f, -4.092f), new Vector3(2.050f, 0.110f, 0.080f), Vector3.zero,
                    70f * mult, 100f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Hull Rear Main Slope", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(0.006f, 1.195f, -3.950f), new Vector3(2.050f, 0.880f, 0.100f), new Vector3(-17.5f, 0f, 0f),
                    70f * mult, 100f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Hull Rear Lower Ramp", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(0.006f, 0.672f, -3.628f), new Vector3(1.930f, 0.620f, 0.080f), new Vector3(-55.3f, 0f, 0f),
                    60f * mult, 90f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Hull Belly", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(0.006f, 0.490f, -0.250f), new Vector3(1.900f, 0.080f, 6.320f), Vector3.zero,
                    50f * mult, 80f * mult, false, false, true);
                CreateArmorPlate(_armorHullHolder, "T-14 Crew Capsule Rear Bulkhead", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.006f, 1.045f, 1.120f), new Vector3(1.980f, 1.120f, 0.120f), Vector3.zero,
                    180f * mult, 250f * mult, false, false, true);
                createdPlates += 7;
            }

            if (_armorTurretHolder != null)
            {
                // 23 CAD-fitted faceted stealth turret shell & bustle plates measured from turret.t14mesh (NO turret ERA, zero protruding corners)
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Front Glacis Shield", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.005f, 0.725f, 0.840f), new Vector3(0.740f, 0.360f, 0.055f), new Vector3(-34.6f, 0.5f, 0f),
                    280f * mult, 480f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Left Cheek (Upper)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-0.590f, 0.675f, 0.835f), new Vector3(0.440f, 0.380f, 0.055f), new Vector3(-32.5f, -28.3f, 0f),
                    260f * mult, 450f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Right Cheek (Upper)", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.560f, 0.660f, 0.815f), new Vector3(0.420f, 0.360f, 0.055f), new Vector3(-32.5f, 28.3f, 0f),
                    260f * mult, 450f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Left Cheek Flank", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-0.840f, 0.680f, 0.595f), new Vector3(0.460f, 0.400f, 0.055f), new Vector3(-31.2f, -38.0f, 0f),
                    220f * mult, 380f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Right Cheek Flank", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.815f, 0.665f, 0.585f), new Vector3(0.450f, 0.390f, 0.055f), new Vector3(-31.2f, 38.0f, 0f),
                    220f * mult, 380f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Left Front Chin", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-0.630f, 0.395f, 0.960f), new Vector3(0.400f, 0.190f, 0.050f), new Vector3(18.1f, -28.0f, 0f),
                    200f * mult, 340f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Right Front Chin", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0.640f, 0.395f, 0.960f), new Vector3(0.400f, 0.190f, 0.050f), new Vector3(18.1f, 28.0f, 0f),
                    200f * mult, 340f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Left Side Fwd Shroud", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-1.060f, 0.675f, 0.330f), new Vector3(0.420f, 0.300f, 0.050f), new Vector3(-22.6f, -73.5f, 0f),
                    120f * mult, 200f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Right Side Fwd Shroud", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(1.035f, 0.670f, 0.320f), new Vector3(0.420f, 0.300f, 0.050f), new Vector3(-22.6f, 73.5f, 0f),
                    120f * mult, 200f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Left Side Main Shroud", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(-1.295f, 0.745f, -0.430f), new Vector3(0.920f, 0.340f, 0.050f), new Vector3(-4.0f, -91.5f, 0f),
                    110f * mult, 180f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Right Side Main Shroud", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(1.265f, 0.745f, -0.400f), new Vector3(0.960f, 0.340f, 0.050f), new Vector3(-5.1f, 92.6f, 0f),
                    110f * mult, 180f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Left Lower Rear Flank", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-0.985f, 0.460f, -0.965f), new Vector3(0.600f, 0.380f, 0.050f), new Vector3(46.4f, -129.4f, 0f),
                    90f * mult, 140f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Right Lower Rear Flank", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(0.925f, 0.460f, -0.965f), new Vector3(0.580f, 0.360f, 0.050f), new Vector3(46.4f, 129.4f, 0f),
                    90f * mult, 140f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Left Rear Taper", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-0.990f, 0.765f, -1.275f), new Vector3(0.380f, 0.230f, 0.050f), new Vector3(-0.3f, -105.0f, 0f),
                    85f * mult, 130f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Right Rear Taper", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(0.900f, 0.765f, -1.305f), new Vector3(0.320f, 0.210f, 0.050f), new Vector3(-2.9f, 99.0f, 0f),
                    85f * mult, 130f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Main Roof", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-0.025f, 0.920f, -0.680f), new Vector3(1.460f, 0.055f, 1.400f), Vector3.zero,
                    65f * mult, 100f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Forward Sloped Roof", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-0.010f, 0.895f, 0.340f), new Vector3(1.140f, 0.055f, 0.620f), new Vector3(6.0f, 0f, 0f),
                    65f * mult, 100f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Bustle Roof", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-0.040f, 0.975f, -2.060f), new Vector3(1.680f, 0.055f, 1.180f), Vector3.zero,
                    55f * mult, 90f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Bustle Floor", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-0.040f, 0.625f, -1.940f), new Vector3(1.600f, 0.045f, 0.880f), Vector3.zero,
                    45f * mult, 75f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Bustle Side L", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-0.915f, 0.840f, -2.060f), new Vector3(1.020f, 0.280f, 0.050f), new Vector3(-4.5f, -92.0f, 0f),
                    50f * mult, 80f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Bustle Side R", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(0.830f, 0.840f, -2.060f), new Vector3(1.020f, 0.280f, 0.050f), new Vector3(-4.0f, 92.0f, 0f),
                    50f * mult, 80f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Bustle Rear Upper", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-0.035f, 0.925f, -2.775f), new Vector3(1.580f, 0.160f, 0.050f), new Vector3(8.9f, 179.4f, 0f),
                    50f * mult, 80f * mult, false, false, true);
                CreateArmorPlate(_armorTurretHolder, "Unmanned Turret Bustle Rear Lower Bevel", donorArmorLayer, donorArmorTag, donorIsTrigger, steelCodex,
                    new Vector3(-0.035f, 0.770f, -2.695f), new Vector3(1.580f, 0.230f, 0.050f), new Vector3(37.3f, 179.0f, 0f),
                    50f * mult, 80f * mult, false, false, true);
                createdPlates += 23;
            }

            if (_armorGunHolder != null)
            {
                CreateArmorPlate(_armorGunHolder, "2A82-1M Gun Mantlet", donorArmorLayer, donorArmorTag, donorIsTrigger, compositeCodex,
                    new Vector3(0f, 0.00f, 0.16f), new Vector3(0.56f, 0.36f, 0.58f), Vector3.zero,
                    320f * mult, 480f * mult, false, false, true);
                createdPlates++;
            }

            // 4. Build dedicated T-14 Armata X-Ray Interior Cutaway Modules (shown cleanly when pressing 'O' or in AAR!)
            int xrayModules = BuildT14XrayInteriorModules();

            if (ActivePlayerT14 == this)
            {
                ActivePlayerT14 = null;
                UnitBoundsCache.Clear();
            }
            if (_armorRigRoot != null) _armorRigRoot.layer = donorArmorLayer;
            if (_armorHullHolder != null) _armorHullHolder.gameObject.layer = donorArmorLayer;
            if (_armorTurretHolder != null) _armorTurretHolder.gameObject.layer = donorArmorLayer;
            if (_armorGunHolder != null) _armorGunHolder.gameObject.layer = donorArmorLayer;
            IgnoreRigCollisionsWithVehicle();

            MelonLogger.Msg("[T14Armata] Precision armor & T-14 X-Ray interior ready: relocated=" + relocatedCrew +
                " crew, retired=" + retiredDonorArmor + " donor armor + " + retiredDonorXray +
                " donor T-80B X-Ray parts, built=" + createdPlates + " T-14 armor plates + " + xrayModules + " T-14 X-Ray modules.");
        }

        private int StripDonorInteriorAndAmmoVisuals(List<Transform> roots, HashSet<int> crewAarIds)
        {
            int retiredDonorXray = 0;
            for (int r = 0; r < roots.Count; r++)
            {
                Transform root = roots[r];
                if (root == null) continue;

                // 1. Permanently strip ALL donor AarVisuals except our 3 real human bodies & tracks
                //    (removes donor seats, monitors, instrument panels, T-80B autoloader ring/arm, ammo!)
                AarVisual[] avs = root.GetComponentsInChildren<AarVisual>(true);
                for (int i = 0; i < avs.Length; i++)
                {
                    AarVisual av = avs[i];
                    if (av == null) continue;
                    if (_armorRigRoot != null && av.transform.IsChildOf(_armorRigRoot.transform)) continue;
                    if (IsOurVisualNode(av.transform)) continue;
                    if (crewAarIds != null && crewAarIds.Contains(av.GetInstanceID())) continue;
                    if (av.GetComponentInParent<BodyPartComponentRegistry>() != null) continue;

                    string an = av.gameObject.name.ToLowerInvariant();
                    if (an.IndexOf("track") >= 0) continue;

                    try
                    {
                        if (AarVisualRenderersField != null)
                        {
                            List<Renderer> rlist = AarVisualRenderersField.GetValue(av) as List<Renderer>;
                            if (rlist != null)
                            {
                                for (int ri = 0; ri < rlist.Count; ri++)
                                {
                                    if (rlist[ri] != null)
                                    {
                                        rlist[ri].enabled = false;
                                        if (_hiddenDonorIds.Add(rlist[ri].GetInstanceID())) _hiddenDonorRenderers.Add(rlist[ri]);
                                    }
                                }
                                rlist.Clear();
                            }
                        }
                    }
                    catch { }

                    av.SpecificRenderers = new Renderer[0];
                    av.enabled = false;
                    Renderer[] rs = av.GetComponentsInChildren<Renderer>(true);
                    for (int ri = 0; ri < rs.Length; ri++)
                    {
                        if (rs[ri] == null) continue;
                        if (rs[ri].GetComponentInParent<BodyPartComponentRegistry>() != null) continue;
                        rs[ri].enabled = false;
                        if (_hiddenDonorIds.Add(rs[ri].GetInstanceID())) _hiddenDonorRenderers.Add(rs[ri]);
                    }
                    UnityEngine.Object.DestroyImmediate(av);
                    retiredDonorXray++;
                }

                // 2. Hide ALL donor visible ammo round meshes inside crew capsule / carousel while KEEPING rk.UseVisibleRounds intact!
                //    (Setting UseVisibleRounds=false broke GHPC's LoadoutManager restock space check & AddClipToAnySlot!)
                GHPC.Weapons.AmmoRack[] racks = root.GetComponentsInChildren<GHPC.Weapons.AmmoRack>(true);
                for (int i = 0; i < racks.Length; i++)
                {
                    GHPC.Weapons.AmmoRack rk = racks[i];
                    if (rk == null || rk.gameObject.name == "T14_Kord_RWS_Rack") continue;
                    HookRackHideCallback(rk);
                    HideRackRenderersOnly(rk);
                }

                // 3. Catch stray non-AarVisual donor interior meshes (seats, monitors, screens, autoloader ring, ammo/charges)
                Renderer[] allRs = root.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < allRs.Length; i++)
                {
                    Renderer rd = allRs[i];
                    if (rd == null) continue;
                    if (_armorRigRoot != null && rd.transform.IsChildOf(_armorRigRoot.transform)) continue;
                    if (IsOurVisualNode(rd.transform)) continue;
                    if (rd.GetComponentInParent<BodyPartComponentRegistry>() != null) continue;
                    string rn = rd.gameObject.name.ToLowerInvariant();
                    if (rn.IndexOf("track") >= 0) continue;
                    bool isDonorClutter =
                        rn.IndexOf("seat") >= 0 || rn.IndexOf("monitor") >= 0 || rn.IndexOf("screen") >= 0 ||
                        rn.IndexOf("instrument") >= 0 || rn.IndexOf("carousel") >= 0 || rn.IndexOf("autoloader") >= 0 ||
                        rn.IndexOf("rammer") >= 0 || rn.IndexOf("hoist") >= 0 || rn.IndexOf("charge") >= 0 ||
                        rn.IndexOf("propellant") >= 0 || rn.IndexOf("ammorack") >= 0 || rn.IndexOf("ammo_rack") >= 0 ||
                        rn.IndexOf("shell") >= 0 || rn.IndexOf("round") >= 0 || rn.IndexOf("pedal") >= 0 ||
                        rn.IndexOf("steering") >= 0 || rn.IndexOf("tiller") >= 0 ||
                        rn.IndexOf("conveyor") >= 0 || rn.IndexOf("cassette") >= 0 || rn.IndexOf("elevator") >= 0 ||
                        rn.IndexOf("dashboard") >= 0 || rn.IndexOf("display") >= 0 || rn.IndexOf("console") >= 0 ||
                        rn.IndexOf("lever") >= 0 || rn.IndexOf("yoke") >= 0 || rn.IndexOf("turret_ring") >= 0;
                    if (isDonorClutter)
                    {
                        rd.enabled = false;
                        if (_hiddenDonorIds.Add(rd.GetInstanceID())) _hiddenDonorRenderers.Add(rd);
                        retiredDonorXray++;
                    }
                }
            }
            return retiredDonorXray;
        }

        private void LogRemainingDonorAarVisuals(List<Transform> roots, HashSet<int> crewAarIds)
        {
            List<string> kept = new List<string>();
            for (int r = 0; r < roots.Count; r++)
            {
                Transform root = roots[r];
                if (root == null) continue;
                AarVisual[] avs = root.GetComponentsInChildren<AarVisual>(true);
                for (int i = 0; i < avs.Length; i++)
                {
                    AarVisual av = avs[i];
                    if (av == null) continue;
                    if (_armorRigRoot != null && av.transform.IsChildOf(_armorRigRoot.transform)) continue;
                    if (IsOurVisualNode(av.transform)) continue;
                    if (crewAarIds != null && crewAarIds.Contains(av.GetInstanceID())) continue;
                    if (av.GetComponentInParent<BodyPartComponentRegistry>() != null) continue;
                    kept.Add(av.gameObject.name);
                }
            }
            MelonLogger.Msg("[T14Armata] Surviving non-crew donor AarVisuals: " + kept.Count +
                (kept.Count > 0 ? (" [" + string.Join(", ", kept.ToArray()) + "]") : " (clean!)"));
        }

        private void HideAmmoSlotList(GHPC.Weapons.AmmoRack rk, FieldInfo listField)
        {
            if (rk == null || listField == null) return;
            try
            {
                System.Collections.IList list = listField.GetValue(rk) as System.Collections.IList;
                if (list == null) return;
                for (int s = 0; s < list.Count; s++)
                {
                    object slotObj = list[s];
                    if (slotObj == null) continue;
                    Transform t = slotObj as Transform;
                    if (t == null)
                    {
                        GameObject go = slotObj as GameObject;
                        if (go != null) t = go.transform;
                    }
                    if (t == null) continue;
                    Renderer[] rs = t.GetComponentsInChildren<Renderer>(true);
                    for (int ri = 0; ri < rs.Length; ri++)
                    {
                        if (rs[ri] != null)
                        {
                            rs[ri].enabled = false;
                            if (_hiddenDonorIds.Add(rs[ri].GetInstanceID())) _hiddenDonorRenderers.Add(rs[ri]);
                        }
                    }
                }
            }
            catch { }
        }

        private void RelocateFunctionalDamageZones()
        {
            if (_armorHullHolder == null) return;
            try
            {
                ChassisDamageManager cdm = GetComponentInChildren<ChassisDamageManager>(true);
                if (cdm != null)
                {
                    MoveHitZoneSafe(cdm.EngineHitZone, _armorHullHolder, new Vector3(0f, 1.04f, -2.38f));
                    MoveHitZoneSafe(cdm.TransmissionHitZone, _armorHullHolder, new Vector3(0f, 1.04f, -3.54f));
                    MoveHitZoneSafe(cdm.RadiatorHitZone, _armorHullHolder, new Vector3(0f, 1.15f, -2.45f));
                }
            }
            catch { }
        }

        private void MoveHitZoneSafe(GHPC.Equipment.DestructibleComponent dc, Transform targetHolder, Vector3 localPos)
        {
            if (dc == null || targetHolder == null) return;
            if (IsCriticalVehicleNode(dc.transform)) return;
            dc.transform.SetParent(targetHolder, true);
            dc.transform.localPosition = localPos;
            dc.transform.localRotation = Quaternion.identity;
        }

        private int BuildT14XrayInteriorModules()
        {
            int count = 0;

            // Color palette matching classic tank X-Ray cutaways:
            Color colBulkhead = new Color(0.28f, 0.58f, 0.68f, 1f);
            Color colAutoloader = new Color(0.95f, 0.72f, 0.14f, 1f); // Gold/Amber = Autoloader & 32-rd Ammo Carousel
            Color colEngine = new Color(0.95f, 0.42f, 0.12f, 1f);     // Orange = A-85-3A X-12 1500hp Engine
            Color colRadiator = new Color(0.82f, 0.34f, 0.18f, 1f);   // Copper = Twin Cooling Radiators
            Color colTrans = new Color(0.96f, 0.62f, 0.16f, 1f);      // Warm Yellow-Orange = Cross-Drive Transmission
            Color colFuel = new Color(0.66f, 0.56f, 0.18f, 1f);       // Olive-Amber = Fuel Cells
            Color colTurretDrive = new Color(0.35f, 0.66f, 0.85f, 1f);// Steel-Cyan = Unmanned Turret Ring & Drive
            Color colFcsOptic = new Color(0.18f, 0.85f, 0.95f, 1f);   // Bright Cyan = Digital FCS / Irbis-K / CITV Optics
            Color colAfghanit = new Color(0.16f, 0.92f, 0.42f, 1f);   // Emerald Green = Afghanit Hard-Kill APS!
            Color colBreech = new Color(0.45f, 0.76f, 0.45f, 1f);     // Gunmetal-Green = 2A82-1M Breech & RWS
            Color colBustle = new Color(0.42f, 0.54f, 0.78f, 1f);     // Slate-Blue = Rear Electronics / APU

            // Parent directly under _hullAnchor / TurretAnchor / GunAnchor (children of Unit.transform, NO colliders!)
            // so BOTH XrayInterior.dll ('O') AND AarController (AAR / HitCam) discover and illuminate all 29 T-14 modules!
            if (_hullAnchor != null)
            {
                // Crew Capsule Rear Isolation Firewall (strictly inside inner hull side [-0.965, +0.976])
                CreateXrayModule(_hullAnchor, "T14_Xray_CrewBulkhead", PrimitiveType.Cube,
                    new Vector3(0.006f, 1.06f, 1.12f), new Vector3(1.84f, 1.04f, 0.08f), Vector3.zero, "bulkhead", colBulkhead);
                count++;

                // 32-Round Vertical Isolated Autoloader Carousel (diam 1.50m leaving room for inner fuel cells!)
                CreateXrayModule(_hullAnchor, "T14_Xray_AutoloaderCarousel", PrimitiveType.Cylinder,
                    new Vector3(0.006f, 0.92f, -0.05f), new Vector3(1.50f, 0.36f, 1.50f), Vector3.zero, "autoloader", colAutoloader);
                CreateXrayModule(_hullAnchor, "T14_Xray_AmmoHoist", PrimitiveType.Cylinder,
                    new Vector3(0.006f, 1.38f, -0.25f), new Vector3(0.46f, 0.32f, 0.46f), Vector3.zero, "autoloader", colAutoloader);
                count += 2;

                // A-85-3A 1500 hp X-12 Diesel Engine Block
                CreateXrayModule(_hullAnchor, "T14_Xray_X12Engine", PrimitiveType.Cube,
                    new Vector3(0.006f, 1.04f, -2.38f), new Vector3(1.10f, 0.84f, 1.64f), Vector3.zero, "engine", colEngine);
                // Twin Side Radiators / Intercoolers (strictly inside rear lower hull side [-0.881, +0.893])
                CreateXrayModule(_hullAnchor, "T14_Xray_Radiator_L", PrimitiveType.Cube,
                    new Vector3(-0.720f, 1.12f, -2.45f), new Vector3(0.24f, 0.62f, 1.56f), Vector3.zero, "radiator", colRadiator);
                CreateXrayModule(_hullAnchor, "T14_Xray_Radiator_R", PrimitiveType.Cube,
                    new Vector3(0.732f, 1.12f, -2.45f), new Vector3(0.24f, 0.62f, 1.56f), Vector3.zero, "radiator", colRadiator);
                // Cross-Drive Automatic Transmission & Final Drives (strictly inside sloped rear hull)
                CreateXrayModule(_hullAnchor, "T14_Xray_Transmission", PrimitiveType.Cube,
                    new Vector3(0.006f, 1.04f, -3.52f), new Vector3(1.68f, 0.54f, 0.50f), Vector3.zero, "trans", colTrans);
                // Left & Right Hull Fuel Cells (strictly inside mid hull side [-0.925, +0.936])
                CreateXrayModule(_hullAnchor, "T14_Xray_Fuel_L", PrimitiveType.Cube,
                    new Vector3(-0.845f, 1.08f, -0.35f), new Vector3(0.14f, 0.54f, 1.44f), Vector3.zero, "fuel", colFuel);
                CreateXrayModule(_hullAnchor, "T14_Xray_Fuel_R", PrimitiveType.Cube,
                    new Vector3(0.857f, 1.08f, -0.35f), new Vector3(0.14f, 0.54f, 1.44f), Vector3.zero, "fuel", colFuel);
                count += 6;
            }

            if (TurretAnchor != null)
            {
                // Unmanned Turret Electric Traverse Ring & Drive
                CreateXrayModule(TurretAnchor, "T14_Xray_TurretRing", PrimitiveType.Cylinder,
                    new Vector3(0f, 0.14f, 0f), new Vector3(1.68f, 0.10f, 1.68f), Vector3.zero, "tdrive", colTurretDrive);
                // Turret Automated Shell Rammer / Feed
                CreateXrayModule(TurretAnchor, "T14_Xray_TurretLoader", PrimitiveType.Cube,
                    new Vector3(0f, 0.48f, -0.62f), new Vector3(0.54f, 0.46f, 1.06f), Vector3.zero, "autoloader", colAutoloader);
                // Digital FCS Core + Gunner Irbis-K Thermal Optic + Commander Panoramic CITV (measured from turret.t14mesh)
                CreateXrayModule(TurretAnchor, "T14_Xray_DigitalFCS", PrimitiveType.Cube,
                    new Vector3(-0.74f, 0.50f, -0.35f), new Vector3(0.46f, 0.40f, 0.78f), Vector3.zero, "fcs", colFcsOptic);
                CreateXrayModule(TurretAnchor, "T14_Xray_IrbisK_Optic", PrimitiveType.Cube,
                    new Vector3(-0.66f, 0.69f, 0.44f), new Vector3(0.30f, 0.26f, 0.48f), Vector3.zero, "fcs", colFcsOptic);
                Transform crwsXrayParent = (_crwsVisualTransform != null) ? _crwsVisualTransform : TurretAnchor;
                Vector3 crwsOffset = (_crwsVisualTransform != null) ? RWS_RIG_LOCAL : Vector3.zero;
                CreateXrayModule(crwsXrayParent, "T14_Xray_CITV_RWS_Pod", PrimitiveType.Cylinder,
                    new Vector3(0.395f, 1.41f, -1.152f) - crwsOffset, new Vector3(0.38f, 0.16f, 0.38f), Vector3.zero, "fcs", colFcsOptic);
                // Roof CRWS Receiver & Cradle (parented to elevating trunnion pivot so X-Ray elevates with the 3D barrel!)
                Transform crwsGunXrayParent = (_crwsGunVisualTransform != null) ? _crwsGunVisualTransform : crwsXrayParent;
                Vector3 crwsGunOffset = (_crwsGunVisualTransform != null) ? (RWS_RIG_LOCAL + RWS_GUN_PIVOT_IN_RIG) : crwsOffset;
                CreateXrayModule(crwsGunXrayParent, "T14_Xray_KordRWS", PrimitiveType.Cube,
                    new Vector3(0.113f, 1.45f, -1.41f) - crwsGunOffset, new Vector3(0.18f, 0.22f, 0.64f), Vector3.zero, "breech", colBreech);
                // Turret Rear Electronics / Auxiliary Power Bustle
                CreateXrayModule(TurretAnchor, "T14_Xray_TurretBustle", PrimitiveType.Cube,
                    new Vector3(0f, 0.76f, -2.04f), new Vector3(1.38f, 0.38f, 1.02f), Vector3.zero, "bustle", colBustle);
                count += 7;

                // Afghanit Hard-Kill APS: 10 Interceptor Launcher Tubes (exact PCA poses from turret.t14mesh)
                Vector3[] leftTubePos = new Vector3[] {
                    new Vector3(-0.920f, 0.413f,  0.566f),
                    new Vector3(-1.073f, 0.396f,  0.250f),
                    new Vector3(-1.135f, 0.412f, -0.085f),
                    new Vector3(-1.058f, 0.412f, -0.404f),
                    new Vector3(-0.969f, 0.427f, -0.703f)
                };
                Vector3[] rightTubePos = new Vector3[] {
                    new Vector3( 0.936f, 0.413f,  0.566f),
                    new Vector3( 1.089f, 0.396f,  0.250f),
                    new Vector3( 1.151f, 0.412f, -0.086f),
                    new Vector3( 1.074f, 0.412f, -0.404f),
                    new Vector3( 0.956f, 0.427f, -0.701f)
                };
                float[] tubeHalfLen = new float[] { 0.223f, 0.224f, 0.202f, 0.202f, 0.214f };
                float[] tubeYawAbs = new float[] { 2.0f, 10.9f, 29.3f, 48.4f, 71.3f };
                for (int i = 0; i < leftTubePos.Length; i++)
                {
                    Vector3 tScale = new Vector3(0.156f, tubeHalfLen[i], 0.156f);
                    CreateXrayModule(TurretAnchor, "T14_Xray_AfghanitTube_L" + (i + 1), PrimitiveType.Cylinder,
                        leftTubePos[i], tScale, new Vector3(88.7f, -tubeYawAbs[i], 0f), "afghanit", colAfghanit);
                    CreateXrayModule(TurretAnchor, "T14_Xray_AfghanitTube_R" + (i + 1), PrimitiveType.Cylinder,
                        rightTubePos[i], tScale, new Vector3(88.7f, tubeYawAbs[i], 0f), "afghanit", colAfghanit);
                    count += 2;
                }
                // 4 Afghanit AESA Radar Arrays flush with dark recessed panels on turret.t14mesh
                CreateXrayModule(TurretAnchor, "T14_Xray_AfghanitRadar_FL", PrimitiveType.Cube,
                    new Vector3(-1.097f, 0.966f, 0.098f), new Vector3(0.295f, 0.168f, 0.036f), new Vector3(-26.9f, -43.0f, 0f), "afghanit", colAfghanit);
                CreateXrayModule(TurretAnchor, "T14_Xray_AfghanitRadar_FR", PrimitiveType.Cube,
                    new Vector3(1.091f, 0.961f, 0.135f), new Vector3(0.295f, 0.172f, 0.036f), new Vector3(-31.4f, 46.1f, 0f), "afghanit", colAfghanit);
                CreateXrayModule(TurretAnchor, "T14_Xray_AfghanitRadar_SL", PrimitiveType.Cube,
                    new Vector3(-1.178f, 0.754f, -1.072f), new Vector3(0.295f, 0.166f, 0.036f), new Vector3(-24.7f, -134.8f, 0f), "afghanit", colAfghanit);
                CreateXrayModule(TurretAnchor, "T14_Xray_AfghanitRadar_SR", PrimitiveType.Cube,
                    new Vector3(1.115f, 0.749f, -1.064f), new Vector3(0.290f, 0.164f, 0.036f), new Vector3(-25.3f, 135.0f, 0f), "afghanit", colAfghanit);
                count += 4;

                // 3 Smoke/Aerosol Grenade Launchers measured directly from turret.t14mesh (2x12 rotating side pods + 1x24 left 3x8 roof mortar bay = 48 rds!)
                Color colSmoke = new Color(0.37f, 0.92f, 0.83f, 1f);
                CreateXrayModule(TurretAnchor, "T14_Xray_SmokePod_L", PrimitiveType.Cube,
                    new Vector3(-1.045f, 1.062f, -0.805f), new Vector3(0.330f, 0.245f, 0.323f), new Vector3(0f, -125.0f, 0f), "smoke", colSmoke);
                CreateXrayModule(TurretAnchor, "T14_Xray_SmokePod_R", PrimitiveType.Cube,
                    new Vector3(0.999f, 1.062f, -0.803f), new Vector3(0.332f, 0.245f, 0.332f), new Vector3(0f, 135.0f, 0f), "smoke", colSmoke);
                // Exact 3x8 vertical mortar bay (24 tubes at Y=[0.692, 0.918], yaw=-33.02 deg — RIGHT side is CRWS pedestal!)
                CreateXrayModule(TurretAnchor, "T14_Xray_SmokeMortar_L", PrimitiveType.Cube,
                    new Vector3(-0.762f, 0.805f, -1.191f), new Vector3(0.191f, 0.227f, 0.506f), new Vector3(0f, -33.02f, 0f), "smoke", colSmoke);
                count += 3;
            }

            if (GunAnchor != null)
            {
                // 125mm 2A82-1M Gun Breech & Recoil Cylinders (Coax PKTM removed per v1.4.5)
                CreateXrayModule(GunAnchor, "T14_Xray_2A82_Breech", PrimitiveType.Cube,
                    new Vector3(0f, 0.02f, -0.45f), new Vector3(0.40f, 0.38f, 1.02f), Vector3.zero, "breech", colBreech);
                count += 1;
            }

            return count;
        }

        private void CreateXrayModule(Transform parent, string name, PrimitiveType shape,
            Vector3 localPos, Vector3 scale, Vector3 localEuler, string matKey, Color color)
        {
            Mesh m = T14MeshAssets.GetPrimitiveMesh(shape);
            Material mat = T14MeshAssets.GetXrayModuleMaterial(matKey, color);
            if (m == null || mat == null) return;

            GameObject go = new GameObject(name);
            go.SetActive(false);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = scale;

            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = m;

            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.enabled = false; // Completely invisible during normal gameplay; lit up cleanly by XrayInterior ('O') & AAR!
            _t14XrayRenderers.Add(mr);

            AarVisual av = go.AddComponent<AarVisual>();
            av.RenderMode = AarVisual.AarVisualRenderMode.XrayOnly;
            av.HideUntilAar = true;
            av.SwitchMaterials = true;
            av.AarMaterial = mat;
            av.SpecificRenderers = new Renderer[] { mr };

            go.SetActive(true);
        }

        private void IgnoreRigCollisionsWithVehicle()
        {
            if (_armorRigRoot == null) return;
            Collider[] rigCols = _armorRigRoot.GetComponentsInChildren<Collider>(true);
            Collider[] vehCols = GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < rigCols.Length; i++)
            {
                if (rigCols[i] == null) continue;
                for (int j = 0; j < vehCols.Length; j++)
                {
                    if (vehCols[j] == null) continue;
                    Physics.IgnoreCollision(rigCols[i], vehCols[j], true);
                }
            }
        }

        private void CreateArmorPlate(Transform parent, string plateName, int layer, string tag, bool isTrigger, ArmorCodexScriptable codex,
            Vector3 localPos, Vector3 size, Vector3 localEuler, float keRha, float ceRha,
            bool isEra, bool isSlat, bool angleMatters)
        {
            GameObject go = new GameObject(plateName);
            go.SetActive(false);
            go.layer = layer;
            try { if (!string.IsNullOrEmpty(tag)) go.tag = tag; } catch { }
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = size;

            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.size = Vector3.one;
            bc.center = Vector3.zero;
            bc.isTrigger = isTrigger;

            UniformArmor ua = go.AddComponent<UniformArmor>();
            ua.SetName(plateName);
            ua.ThicknessListed = UniformArmor.ThicknessMode.RHAE;
            ua.PrimarySabotRha = keRha;
            ua.PrimaryHeatRha = ceRha;
            ua.SecondarySabotRha = isEra ? 20f : (keRha * 0.5f);
            ua.SecondaryHeatRha = isEra ? 20f : (ceRha * 0.5f);
            ua.AngleMatters = angleMatters;
            ua.DetonatedObjects = new GameObject[0];
            ua.UndetonatedObjects = new GameObject[0];

            if (UniformArmorTypeField != null && codex != null) UniformArmorTypeField.SetValue(ua, codex);
            if (UniformArmorIsEraField != null) UniformArmorIsEraField.SetValue(ua, isEra);
            if (UniformArmorIsSlatField != null) UniformArmorIsSlatField.SetValue(ua, isSlat);
            if (UniformArmorUnitField != null && UnitComp != null) UniformArmorUnitField.SetValue(ua, UnitComp);

            go.SetActive(true);
        }

        private void CreateTriangularWedgeArmorPlate(Transform parent, string plateName, int layer, string tag, bool isTrigger, ArmorCodexScriptable codex,
            float centerX, float thickX, Vector2[] triZY, float keRha, float ceRha,
            bool isEra, bool isSlat, bool angleMatters)
        {
            if (triZY == null || triZY.Length != 3) return;
            GameObject go = new GameObject(plateName);
            go.SetActive(false);
            go.layer = layer;
            try { if (!string.IsNullOrEmpty(tag)) go.tag = tag; } catch { }
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            float x0 = centerX - thickX * 0.5f;
            float x1 = centerX + thickX * 0.5f;
            Vector3[] verts = new Vector3[] {
                new Vector3(x0, triZY[0].y, triZY[0].x),
                new Vector3(x0, triZY[1].y, triZY[1].x),
                new Vector3(x0, triZY[2].y, triZY[2].x),
                new Vector3(x1, triZY[0].y, triZY[0].x),
                new Vector3(x1, triZY[1].y, triZY[1].x),
                new Vector3(x1, triZY[2].y, triZY[2].x)
            };
            // Outward-wound CW triangles for Unity LH convex MeshCollider
            int[] tris = new int[] {
                0, 1, 2,  3, 5, 4,
                0, 3, 4,  0, 4, 1,
                1, 4, 5,  1, 5, 2,
                2, 5, 3,  2, 3, 0
            };

            Mesh mesh = new Mesh();
            mesh.name = plateName + "_WedgeMesh";
            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            MeshCollider mc = go.AddComponent<MeshCollider>();
            mc.sharedMesh = mesh;
            mc.convex = true;
            mc.isTrigger = isTrigger;

            UniformArmor ua = go.AddComponent<UniformArmor>();
            ua.SetName(plateName);
            ua.ThicknessListed = UniformArmor.ThicknessMode.RHAE;
            ua.PrimarySabotRha = keRha;
            ua.PrimaryHeatRha = ceRha;
            ua.SecondarySabotRha = isEra ? 20f : (keRha * 0.5f);
            ua.SecondaryHeatRha = isEra ? 20f : (ceRha * 0.5f);
            ua.AngleMatters = angleMatters;
            ua.DetonatedObjects = new GameObject[0];
            ua.UndetonatedObjects = new GameObject[0];

            if (UniformArmorTypeField != null && codex != null) UniformArmorTypeField.SetValue(ua, codex);
            if (UniformArmorIsEraField != null) UniformArmorIsEraField.SetValue(ua, isEra);
            if (UniformArmorIsSlatField != null) UniformArmorIsSlatField.SetValue(ua, isSlat);
            if (UniformArmorUnitField != null && UnitComp != null) UniformArmorUnitField.SetValue(ua, UnitComp);

            go.SetActive(true);
        }

        private static AmmoClipCodexScriptable _clipVacuum;
        private static AmmoClipCodexScriptable _clipHeat;
        private static AmmoClipCodexScriptable _clipHe;
        private static AmmoClipCodexScriptable _clipAtgm;
        private static AmmoType _cachedKordAmmo;
        private static AmmoCodexScriptable _cachedKordCodex;
        private static AmmoType.AmmoClip _cachedKordClip;
        private static WeaponSystemCodexScriptable _gunCodex2A82;
        private static WeaponSystemCodexScriptable _gunCodexKordRws;

        private void SetupWeaponsAndAmmo()
        {
            WeaponsManager wm = GetComponent<WeaponsManager>();
            LoadoutManager lm = GetComponent<LoadoutManager>();
            if (wm == null || wm.Weapons == null || wm.Weapons.Length == 0) return;

            // Identify Main Gun, Coaxial PKTM, and RoofGun (if present)
            WeaponSystemInfo mainInfo = null;
            WeaponSystemInfo coaxInfo = null;
            WeaponSystemInfo roofInfo = null;

            for (int i = 0; i < wm.Weapons.Length; i++)
            {
                WeaponSystemInfo wsi = wm.Weapons[i];
                if (wsi == null || wsi.Weapon == null) continue;
                if (wsi.Role == WeaponSystemRole.MainGun && mainInfo == null) mainInfo = wsi;
                else if (wsi.Role == WeaponSystemRole.Coaxial && coaxInfo == null) coaxInfo = wsi;
                else if (wsi.Role == WeaponSystemRole.RoofGun && roofInfo == null) roofInfo = wsi;
            }
            if (mainInfo == null) mainInfo = wm.Weapons[0];

            MainWeaponInfo = mainInfo;
            MainWeapon = mainInfo.Weapon;
            MainFcs = MainWeapon.FCS;
            if (coaxInfo != null) CoaxWeapon = coaxInfo.Weapon;
            if (roofInfo != null)
            {
                RwsWeaponInfo = roofInfo;
                RoofWeapon = roofInfo.Weapon;
            }

            // 1. Main Gun: 125mm 2A82-1M
            mainInfo.Name = "125mm 2A82-1M";
            FieldInfo codexField = AccessTools.Field(typeof(WeaponSystem), "CodexEntry");
            if (codexField != null)
            {
                WeaponSystemCodexScriptable origCodex = codexField.GetValue(MainWeapon) as WeaponSystemCodexScriptable;
                if (_gunCodex2A82 == null && origCodex != null)
                {
                    _gunCodex2A82 = ScriptableObject.CreateInstance<WeaponSystemCodexScriptable>();
                    _gunCodex2A82.name = "T14_2A82_1M";
                    _gunCodex2A82.FriendlyName = "125mm 2A82-1M";
                    _gunCodex2A82.CaliberMm = 125f;
                    _gunCodex2A82.Type = origCodex.Type;
                    _gunCodex2A82.hideFlags = HideFlags.DontUnloadUnusedAsset;
                }
                if (_gunCodex2A82 != null) codexField.SetValue(MainWeapon, _gunCodex2A82);
            }

            if (MainWeapon.MuzzleIdentity != null && GunAnchor != null)
            {
                MainWeapon.MuzzleIdentity.position = GunAnchor.TransformPoint(new Vector3(0f, 0f, MUZZLE_LOCAL_Z));
            }

            // 2. Clone donor coaxial MG ballistics for T-14's 12.7mm Kord RWS (donor coax is removed in SetupOpticsAndFcs!)
            if (CoaxWeapon != null)
            {
                BuildKordRwsAmmo(CoaxWeapon);
                MelonLogger.Msg("[T14Armata] Cloned donor MG ballistics for 12.7mm Kord RWS (donor coax queued for removal).");
            }

            // 3. Upgrade donor RoofGun too if present
            if (RoofWeapon != null)
            {
                roofInfo.Name = "12.7mm Kord RWS";
                if (RoofWeapon.MuzzleIdentity != null && TurretAnchor != null)
                {
                    RoofWeapon.MuzzleIdentity.position = TurretAnchor.TransformPoint(RWS_MUZZLE_LOCAL);
                }
                BuildKordRwsAmmo(RoofWeapon);
            }

            // 4. Upgrade 125mm 2A82-1M Ammo Clips (and track old->new clip/ammo map so ZERO donor 3BM32 rounds survive!)
            _ammoClipUpgradeMap.Clear();
            _ammoTypeUpgradeMap.Clear();
            _primaryUpgradedClip = null;
            if (lm != null && lm.LoadedAmmoTypes != null)
            {
                AmmoClipCodexScriptable[] clips = lm.LoadedAmmoTypes;
                for (int i = 0; i < clips.Length; i++)
                {
                    AmmoClipCodexScriptable c = clips[i];
                    if (c == null || c.ClipType == null || c.ClipType.MinimalPattern == null || c.ClipType.MinimalPattern.Length == 0) continue;
                    AmmoCodexScriptable baseAmmoCodex = c.ClipType.MinimalPattern[0];
                    if (baseAmmoCodex == null || baseAmmoCodex.AmmoType == null) continue;

                    AmmoType.AmmoShortName sn = baseAmmoCodex.AmmoType.ShortName;
                    AmmoClipCodexScriptable replacement = null;

                    if (sn == AmmoType.AmmoShortName.Sabot || baseAmmoCodex.AmmoType.Category == AmmoType.AmmoCategory.Penetrator)
                    {
                        if (_clipVacuum == null)
                        {
                            _clipVacuum = CloneAndUpgradeClip(c, "3BM70 Vacuum-2 APFSDS",
                                T14Config.ApfsdsPenMm.Value, T14Config.ApfsdsVelocity.Value, 5.4f, -1f, false);
                        }
                        replacement = _clipVacuum;
                    }
                    else if (sn == AmmoType.AmmoShortName.Heat)
                    {
                        if (_clipHeat == null)
                        {
                            _clipHeat = CloneAndUpgradeClip(c, "3BK31 Tandem HEAT",
                                850f, 950f, -1f, -1f, true);
                        }
                        replacement = _clipHeat;
                    }
                    else if (sn == AmmoType.AmmoShortName.He)
                    {
                        if (_clipHe == null)
                        {
                            _clipHe = CloneAndUpgradeClip(c, "3OF82 Telnik HE-Frag",
                                -1f, 900f, -1f, 4.5f, false);
                        }
                        replacement = _clipHe;
                    }
                    else if (sn == AmmoType.AmmoShortName.Missile)
                    {
                        if (_clipAtgm == null)
                        {
                            // Javelin-like 150 m/s top-attack cruise + 16 rad/s turn rate + zero wobble/spiral = tight 9.4m turn radius (zero orbiting!)
                            _clipAtgm = CloneAndUpgradeClip(c, "3UBK25 Sokol-V ATGM",
                                900f, 150f, -1f, -1f, true);
                            if (_clipAtgm != null && _clipAtgm.ClipType != null &&
                                _clipAtgm.ClipType.MinimalPattern != null && _clipAtgm.ClipType.MinimalPattern.Length > 0 &&
                                _clipAtgm.ClipType.MinimalPattern[0] != null && _clipAtgm.ClipType.MinimalPattern[0].AmmoType != null)
                            {
                                AmmoType at = _clipAtgm.ClipType.MinimalPattern[0].AmmoType;
                                at.TurnSpeed = 16.0f;
                                at.NoisePowerX = 0f;
                                at.NoisePowerY = 0f;
                                at.SpiralPower = 0f;
                                at.SpiralAngularRate = 0f;
                                at.GuidanceLeadDistance = 0f;
                                at.LockoutForcedElevation = 0f;
                                at.GuidanceLockoutTime = 0.04f;
                                at.ImpactFuseTime = 0f;
                                at.RangedFuseTime = 0f;
                                at.MaximumRange = Mathf.Max(at.MaximumRange, 5000f);
                            }
                        }
                        replacement = _clipAtgm;
                    }

                    if (replacement != null)
                    {
                        _ammoClipUpgradeMap[c.ClipType] = replacement.ClipType;
                        if (replacement.ClipType != null && replacement.ClipType.MinimalPattern != null && replacement.ClipType.MinimalPattern.Length > 0 && replacement.ClipType.MinimalPattern[0] != null)
                        {
                            _ammoTypeUpgradeMap[baseAmmoCodex.AmmoType] = replacement.ClipType.MinimalPattern[0].AmmoType;
                        }
                        if (_primaryUpgradedClip == null) _primaryUpgradedClip = replacement;

                        clips[i] = replacement;
                        if (lm.LoadedAmmoList != null && lm.LoadedAmmoList.AmmoClips != null && i < lm.LoadedAmmoList.AmmoClips.Length)
                        {
                            lm.LoadedAmmoList.AmmoClips[i] = replacement;
                        }
                    }
                }

                MainGun mg = GetComponentInChildren<MainGun>(true);
                if (mg != null && mg.Ammo != null)
                {
                    for (int i = 0; i < mg.Ammo.Length && i < clips.Length; i++)
                    {
                        if (clips[i] != null && clips[i].ClipType != null && clips[i].ClipType.MinimalPattern != null && clips[i].ClipType.MinimalPattern.Length > 0)
                        {
                            mg.Ammo[i] = clips[i].ClipType.MinimalPattern[0];
                            if (mg.AvailableAmmo != null && i < mg.AvailableAmmo.Length)
                            {
                                mg.AvailableAmmo[i] = mg.Ammo[i].AmmoType;
                            }
                        }
                    }
                }

                try { lm.SpawnCurrentLoadout(true); } catch { }
                SyncMainFeedAndRacksToUpgradedAmmo();
                GHPC.Weapons.AmmoRack[] allRacksAfter = GetComponentsInChildren<GHPC.Weapons.AmmoRack>(true);
                StringBuilder rlog = new StringBuilder();
                for (int r = 0; r < allRacksAfter.Length; r++)
                {
                    GHPC.Weapons.AmmoRack rk = allRacksAfter[r];
                    if (rk == null || rk.gameObject.name == "T14_Kord_RWS_Rack") continue;
                    HookRackHideCallback(rk);
                    HideRackRenderersOnly(rk);
                    int vs = (rk.VisualSlots != null) ? rk.VisualSlots.Count : -1;
                    int sc = (rk.StoredClips != null) ? rk.StoredClips.Count : -1;
                    if (rlog.Length > 0) rlog.Append(", ");
                    rlog.Append(rk.Name + "(vis=" + rk.UseVisibleRounds + ",slots=" + vs + ",stored=" + sc + ")");
                }
                MelonLogger.Msg("[T14Armata][Ammo] Upgraded 3BM70 Vacuum-2 (" + T14Config.ApfsdsPenMm.Value.ToString("F0") + "mm pen @ " +
                    T14Config.ApfsdsVelocity.Value.ToString("F0") + " m/s). Racks: [" + rlog.ToString() + "]");
            }

            if (MainWeapon.Feed != null)
            {
                ScaleAutoloaderReload(MainWeapon.Feed, Mathf.Clamp(T14Config.ReloadSeconds.Value, 2.5f, 12.0f));
            }
        }

        private void SyncMainFeedAndRacksToUpgradedAmmo()
        {
            if (MainWeapon == null || _primaryUpgradedClip == null || _primaryUpgradedClip.ClipType == null) return;
            try
            {
                // 1. Replace any lingering donor clip references inside ALL donor AmmoRacks (eliminates 3BM32 ghost counts!)
                GHPC.Weapons.AmmoRack[] racks = GetComponentsInChildren<GHPC.Weapons.AmmoRack>(true);
                for (int r = 0; r < racks.Length; r++)
                {
                    GHPC.Weapons.AmmoRack rk = racks[r];
                    if (rk == null || rk.gameObject.name == "T14_Kord_RWS_Rack") continue;
                    if (rk.ClipTypes != null)
                    {
                        AmmoType.AmmoClip[] cts = rk.ClipTypes;
                        bool changed = false;
                        for (int i = 0; i < cts.Length; i++)
                        {
                            AmmoType.AmmoClip repl;
                            if (cts[i] != null && _ammoClipUpgradeMap.TryGetValue(cts[i], out repl))
                            {
                                cts[i] = repl;
                                changed = true;
                            }
                        }
                        if (changed) rk.ClipTypes = cts;
                    }
                    if (rk.StoredClips != null)
                    {
                        List<AmmoType.AmmoClip> sc = rk.StoredClips;
                        for (int i = 0; i < sc.Count; i++)
                        {
                            AmmoType.AmmoClip repl;
                            if (sc[i] != null && _ammoClipUpgradeMap.TryGetValue(sc[i], out repl))
                            {
                                sc[i] = repl;
                            }
                        }
                    }
                }

                // 2. Replace LoadedClipType, QueuedClipType, _queuedClipTypeLockedIn, AmmoTypeInBreech & internal round queues in AmmoFeed!
                AmmoFeed feed = MainWeapon.Feed;
                if (feed != null)
                {
                    AmmoType.AmmoClip firstClip = _primaryUpgradedClip.ClipType;
                    AmmoType firstAmmo = firstClip.MinimalPattern[0].AmmoType;

                    feed.SetNextClipType(firstClip);

                    FieldInfo loadedClipF = AccessTools.Field(typeof(AmmoFeed), "<LoadedClipType>k__BackingField");
                    FieldInfo queuedClipF = AccessTools.Field(typeof(AmmoFeed), "<QueuedClipType>k__BackingField");
                    FieldInfo lockedClipF = AccessTools.Field(typeof(AmmoFeed), "_queuedClipTypeLockedIn");
                    FieldInfo breechF = AccessTools.Field(typeof(AmmoFeed), "<AmmoTypeInBreech>k__BackingField");
                    FieldInfo mainQF = AccessTools.Field(typeof(AmmoFeed), "_feedClipMain");
                    FieldInfo auxQF = AccessTools.Field(typeof(AmmoFeed), "_feedClipAux");

                    if (loadedClipF != null)
                    {
                        AmmoType.AmmoClip cur = loadedClipF.GetValue(feed) as AmmoType.AmmoClip;
                        AmmoType.AmmoClip repl;
                        loadedClipF.SetValue(feed, (cur != null && _ammoClipUpgradeMap.TryGetValue(cur, out repl)) ? repl : firstClip);
                    }
                    if (queuedClipF != null)
                    {
                        AmmoType.AmmoClip cur = queuedClipF.GetValue(feed) as AmmoType.AmmoClip;
                        AmmoType.AmmoClip repl;
                        queuedClipF.SetValue(feed, (cur != null && _ammoClipUpgradeMap.TryGetValue(cur, out repl)) ? repl : firstClip);
                    }
                    if (lockedClipF != null)
                    {
                        AmmoType.AmmoClip cur = lockedClipF.GetValue(feed) as AmmoType.AmmoClip;
                        AmmoType.AmmoClip repl;
                        if (cur != null && _ammoClipUpgradeMap.TryGetValue(cur, out repl)) lockedClipF.SetValue(feed, repl);
                    }

                    ReplaceAmmoQueueEntries(feed, mainQF, firstAmmo);
                    ReplaceAmmoQueueEntries(feed, auxQF, firstAmmo);

                    if (breechF != null && firstAmmo != null)
                    {
                        AmmoType curBreech = breechF.GetValue(feed) as AmmoType;
                        AmmoType replBreech;
                        AmmoType targetBreech = (curBreech != null && _ammoTypeUpgradeMap.TryGetValue(curBreech, out replBreech)) ? replBreech : firstAmmo;
                        breechF.SetValue(feed, targetBreech);
                        FieldInfo curAmmoF = AccessTools.Field(typeof(WeaponSystem), "<CurrentAmmoType>k__BackingField");
                        if (curAmmoF != null) curAmmoF.SetValue(MainWeapon, targetBreech);
                        try
                        {
                            FieldInfo evNewClipF = AccessTools.Field(typeof(AmmoFeed), "LoadedNewClip");
                            if (evNewClipF != null)
                            {
                                Action<AmmoType.AmmoClip> del = evNewClipF.GetValue(feed) as Action<AmmoType.AmmoClip>;
                                if (del != null) del.Invoke(firstClip);
                            }
                            FieldInfo evRoundF = AccessTools.Field(typeof(AmmoFeed), "LoadedRoundInBreech");
                            if (evRoundF != null)
                            {
                                Action<AmmoType> del = evRoundF.GetValue(feed) as Action<AmmoType>;
                                if (del != null) del.Invoke(targetBreech);
                            }
                        }
                        catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata] SyncMainFeedAndRacksToUpgradedAmmo warning: " + ex.Message);
            }
        }

        private void ReplaceAmmoQueueEntries(AmmoFeed feed, FieldInfo qField, AmmoType fallbackAmmo)
        {
            if (feed == null || qField == null) return;
            Queue<AmmoType> q = qField.GetValue(feed) as Queue<AmmoType>;
            if (q == null || q.Count == 0) return;
            AmmoType[] items = q.ToArray();
            q.Clear();
            for (int i = 0; i < items.Length; i++)
            {
                AmmoType repl;
                if (items[i] != null && _ammoTypeUpgradeMap.TryGetValue(items[i], out repl)) q.Enqueue(repl);
                else q.Enqueue(items[i] != null ? items[i] : fallbackAmmo);
            }
        }

        private void BuildKordRwsAmmo(WeaponSystem donorMg)
        {
            if (_cachedKordAmmo != null && _cachedKordClip != null)
            {
                RwsAmmoType = _cachedKordAmmo;
                RwsAmmoMax = Mathf.Max(1, _cachedKordClip.Capacity);
                RwsAmmoRemaining = RwsAmmoMax;
                return;
            }
            if (donorMg == null) return;

            // Use the 100% UNMODIFIED native donor MG bullet & clip (no 12.7mm / 32mm pen buff!)
            AmmoType.AmmoClip srcClip = null;
            if (donorMg.Feed != null)
            {
                srcClip = donorMg.Feed.LoadedClipType;
                if (srcClip == null && donorMg.Feed.ReadyRack != null &&
                    donorMg.Feed.ReadyRack.ClipTypes != null && donorMg.Feed.ReadyRack.ClipTypes.Length > 0)
                {
                    srcClip = donorMg.Feed.ReadyRack.ClipTypes[0];
                }
            }

            AmmoType src = donorMg.CurrentAmmoType;
            if (src == null && donorMg.Feed != null) src = donorMg.Feed.AmmoTypeInBreech;
            if (src == null && srcClip != null && srcClip.MinimalPattern != null &&
                srcClip.MinimalPattern.Length > 0 && srcClip.MinimalPattern[0] != null)
            {
                src = srcClip.MinimalPattern[0].AmmoType;
            }
            if (src == null) return;

            _cachedKordAmmo = src;
            RwsAmmoType = _cachedKordAmmo;

            if (srcClip != null)
            {
                _cachedKordClip = srcClip;
                if (srcClip.MinimalPattern != null && srcClip.MinimalPattern.Length > 0)
                {
                    _cachedKordCodex = srcClip.MinimalPattern[0];
                }
            }
            else
            {
                if (_cachedKordCodex == null)
                {
                    _cachedKordCodex = ScriptableObject.CreateInstance<AmmoCodexScriptable>();
                    _cachedKordCodex.name = "T14_RWS_DonorBullet";
                    _cachedKordCodex.AmmoType = _cachedKordAmmo;
                    _cachedKordCodex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                }
                _cachedKordClip = new AmmoType.AmmoClip();
                _cachedKordClip.Name = string.IsNullOrEmpty(src.Name) ? "Donor MG Belt" : src.Name;
                _cachedKordClip.Capacity = Mathf.Max(50, T14Config.RwsAmmoCapacity.Value);
                _cachedKordClip.MinimalPattern = new AmmoCodexScriptable[] { _cachedKordCodex };
            }

            RwsAmmoMax = Mathf.Max(1, _cachedKordClip.Capacity);
            RwsAmmoRemaining = RwsAmmoMax;

            MelonLogger.Msg(string.Format(
                "[T14Armata][RWS] Using UNMODIFIED donor MG bullet: '{0}' ({1:F1}mm, {2:F1}mm pen @ {3:F0} m/s, mass={4:F4}kg, clip='{5}' x{6}).",
                src.Name, src.Caliber, src.RhaPenetration, src.MuzzleVelocity, src.Mass,
                _cachedKordClip.Name, _cachedKordClip.Capacity));
        }

        private static AmmoClipCodexScriptable CloneAndUpgradeClip(AmmoClipCodexScriptable donorClip, string newName,
            float newPen, float newVel, float newMass, float newTnt, bool tandem)
        {
            AmmoCodexScriptable srcCodex = donorClip.ClipType.MinimalPattern[0];
            AmmoType src = srcCodex.AmmoType;

            AmmoType copy = new AmmoType();
            FieldInfo[] fields = typeof(AmmoType).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            for (int i = 0; i < fields.Length; i++)
            {
                fields[i].SetValue(copy, fields[i].GetValue(src));
            }

            copy.Name = newName;
            copy.CachedIndex = -1;
            if (newPen > 0f) copy.RhaPenetration = newPen;
            if (newVel > 0f) copy.MuzzleVelocity = newVel;
            if (newMass > 0f) copy.Mass = newMass;
            if (newTnt > 0f) copy.TntEquivalentKg = newTnt;
            if (tandem)
            {
                copy.Tandem = true;
                copy.IgnoreSlat = true;
            }
            if (copy.Category == AmmoType.AmmoCategory.Penetrator)
            {
                copy.Normalize = true;
                copy.SpallMultiplier = Mathf.Max(copy.SpallMultiplier, 1.3f);
            }

            AmmoCodexScriptable newCodex = ScriptableObject.CreateInstance<AmmoCodexScriptable>();
            newCodex.name = "T14_" + newName.Replace(" ", "_");
            newCodex.AmmoType = copy;
            newCodex.hideFlags = HideFlags.DontUnloadUnusedAsset;

            if (src.VisualModel != null)
            {
                try
                {
                    GameObject vis = UnityEngine.Object.Instantiate(src.VisualModel);
                    vis.name = newCodex.name + "_visual";
                    vis.SetActive(false);
                    UnityEngine.Object.DontDestroyOnLoad(vis);
                    AmmoStoredVisual asv = vis.GetComponent<AmmoStoredVisual>();
                    if (asv != null)
                    {
                        asv.AmmoScriptable = newCodex;
                        if (asv.ChargeVisual != null)
                        {
                            Renderer[] crs = asv.ChargeVisual.GetComponentsInChildren<Renderer>(true);
                            for (int cr = 0; cr < crs.Length; cr++)
                            {
                                if (crs[cr] != null) crs[cr].enabled = false;
                            }
                        }
                    }
                    Renderer[] vrs = vis.GetComponentsInChildren<Renderer>(true);
                    for (int vr = 0; vr < vrs.Length; vr++)
                    {
                        if (vrs[vr] != null) vrs[vr].enabled = false;
                    }
                    copy.VisualModel = vis;
                }
                catch { }
            }

            try
            {
                if (BallisticComputerRepository.Instance != null)
                {
                    BallisticComputerRepository.Instance.RegisterAmmoType(copy);
                }
            }
            catch { }

            AmmoType.AmmoClip clip = new AmmoType.AmmoClip();
            clip.Name = newName;
            clip.Capacity = donorClip.ClipType.Capacity;
            clip.MinimalPattern = new AmmoCodexScriptable[] { newCodex };

            AmmoClipCodexScriptable clipCodex = ScriptableObject.CreateInstance<AmmoClipCodexScriptable>();
            clipCodex.name = newCodex.name + "_clip";
            clipCodex.ClipType = clip;
            clipCodex.CompatibleWeaponSystems = donorClip.CompatibleWeaponSystems;
            clipCodex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return clipCodex;
        }

        private static void ScaleAutoloaderReload(AmmoFeed feed, float targetSeconds)
        {
            FieldInfo durField = AccessTools.Field(typeof(AmmoFeed.ReloadStage), "Duration");
            float curTotal = 0f;

            if (feed.ClipReloadStages != null)
            {
                for (int i = 0; i < feed.ClipReloadStages.Length; i++)
                {
                    if (feed.ClipReloadStages[i] == null) continue;
                    float d = (durField != null) ? (float)durField.GetValue(feed.ClipReloadStages[i]) : feed.ClipReloadStages[i].LiveDuration;
                    curTotal += d;
                }
            }
            if (feed.RoundCycleStages != null)
            {
                for (int i = 0; i < feed.RoundCycleStages.Length; i++)
                {
                    if (feed.RoundCycleStages[i] == null) continue;
                    float d = (durField != null) ? (float)durField.GetValue(feed.RoundCycleStages[i]) : feed.RoundCycleStages[i].LiveDuration;
                    curTotal += d;
                }
            }

            if (curTotal <= 0.5f) return;
            float ratio = targetSeconds / curTotal;

            ScaleStageArray(feed.ClipReloadStages, ratio, durField);
            ScaleStageArray(feed.RoundCycleStages, ratio, durField);

            FieldInfo totalReloadField = AccessTools.Field(typeof(AmmoFeed), "_totalReloadTime");
            FieldInfo totalCycleField = AccessTools.Field(typeof(AmmoFeed), "_totalCycleTime");
            if (totalReloadField != null) totalReloadField.SetValue(feed, (float)totalReloadField.GetValue(feed) * ratio);
            if (totalCycleField != null) totalCycleField.SetValue(feed, (float)totalCycleField.GetValue(feed) * ratio);
        }

        private static void ScaleStageArray(AmmoFeed.ReloadStage[] stages, float ratio, FieldInfo durField)
        {
            if (stages == null) return;
            for (int i = 0; i < stages.Length; i++)
            {
                if (stages[i] == null) continue;
                if (durField != null)
                {
                    float d = (float)durField.GetValue(stages[i]);
                    durField.SetValue(stages[i], d * ratio);
                }
                stages[i].LiveDuration *= ratio;
            }
        }

        private void SetupOpticsAndFcs()
        {
            Material bwThermalMat = T14MeshAssets.GetMonochromeThermalMaterial();

            // 1. Disable ALL donor SimpleNightVision components (zero green NVD tint!)
            SimpleNightVision[] snvs = GetComponentsInChildren<SimpleNightVision>(true);
            for (int i = 0; i < snvs.Length; i++)
            {
                if (snvs[i] == null) continue;
                try
                {
                    if (SimpleNightVisionPostField != null)
                    {
                        PostProcessVolume pv = SimpleNightVisionPostField.GetValue(snvs[i]) as PostProcessVolume;
                        if (pv != null)
                        {
                            pv.enabled = false;
                            pv.weight = 0f;
                        }
                    }
                }
                catch { }
                snvs[i].enabled = false;
            }

            // 2. Safely upgrade FireControlSystem & Gunner Sights (T-90M Sosna-U / Irbis-K 4-stage high zoom: 6x / 13.3x / 26.7x / 52.2x!)
            float[] gunnerFovs = new float[] { 10.0f, 4.5f, 2.25f, 1.15f };
            float[] rwsFovs = new float[] { 15.0f, 6.0f, 2.5f, 1.4f };
            CameraSlot gunnerDaySlot = null;

            FireControlSystem[] fcsList = GetComponentsInChildren<FireControlSystem>(true);
            for (int i = 0; i < fcsList.Length; i++)
            {
                FireControlSystem fcs = fcsList[i];
                if (fcs == null) continue;
                if (MainFcs == null) MainFcs = fcs;

                fcs.DynamicLead = true;
                fcs.SuperelevateWeapon = true;
                fcs.SuperleadWeapon = true;
                fcs.RecordTraverseRateBuffer = true;
                fcs.MaxLaserRange = 5000f;
                fcs.FireGateAngle = 2.0f;
                fcs.RegisteredRangeLimits = new Vector2(100f, 5000f);

                // Day Sight (keep native Alignment intact so turret slews smoothly!)
                UsableOptic dayOptic = fcs.MainOptic;
                if (dayOptic != null)
                {
                    dayOptic.CantCorrect = true;
                    dayOptic.CantCorrectMaxSpeed = 60f;
                    if (dayOptic.slot != null)
                    {
                        gunnerDaySlot = dayOptic.slot;
                        GunnerDaySlot = dayOptic.slot;
                        dayOptic.slot.NightSightAtNightOnly = false;
                        dayOptic.slot.DefaultFov = gunnerFovs[0];
                        dayOptic.slot.OtherFovs = new float[] { gunnerFovs[1], gunnerFovs[2], gunnerFovs[3] };
                        dayOptic.slot.WrapFovLevels = false;
                        dayOptic.slot.BaseBlur = 0f;
                        dayOptic.slot.VibrationPreBlur = false;
                        dayOptic.slot.ZoomInAudioEvent = "event:/Effects/Optic/Optic_Zoom_In";
                        dayOptic.slot.ZoomOutAudioEvent = "event:/Effects/Optic/Optic_Zoom_Out";
                    }
                    if (T14Config.ShowTvdCrosshairGui.Value) HideDonorReticle(dayOptic);
                }

                // Gunner TVD Thermal Sight (Irbis-K: high 4-stage zoom + monochrome B&W + hide old 1970s TPN-3 reticle for crisp T-90M-style TVD GUI!)
                UsableOptic nightOptic = fcs.NightOptic;
                if (nightOptic == null && dayOptic != null && dayOptic.slot != null && dayOptic.slot.LinkedNightSight != null)
                {
                    nightOptic = dayOptic.slot.LinkedNightSight.PairedOptic;
                }
                if (nightOptic != null)
                {
                    StripGreenNvdPostProcessing(nightOptic);
                    nightOptic.FCS = fcs;
                    if (dayOptic != null)
                    {
                        nightOptic.Alignment = dayOptic.Alignment;
                        if (nightOptic.RegisteredAmmoTypes == null || nightOptic.RegisteredAmmoTypes.Length == 0)
                        {
                            nightOptic.RegisteredAmmoTypes = dayOptic.RegisteredAmmoTypes;
                        }
                    }
                    nightOptic.RotateAzimuth = true;
                    nightOptic.RotateElevation = true;
                    nightOptic.CantCorrect = true;
                    nightOptic.CantCorrectMaxSpeed = 60f;
                    nightOptic.ZeroOutInvalidRange = false;

                    // Hide clunky old 1970s TPN-3 reticle mesh & posts so our crisp T-90M-style outlined '+' TVD crosshair shines cleanly!
                    if (T14Config.ShowTvdCrosshairGui.Value)
                    {
                        HideDonorReticle(nightOptic);
                    }

                    if (nightOptic.slot != null)
                    {
                        GunnerThermalSlot = nightOptic.slot;
                        ConfigureMonochromeThermalSlot(nightOptic.slot, bwThermalMat, gunnerFovs);
                    }
                }
            }

            // 3. Upgrade ALL remaining UsableOptics
            UsableOptic[] allOptics = GetComponentsInChildren<UsableOptic>(true);
            for (int i = 0; i < allOptics.Length; i++)
            {
                UsableOptic uo = allOptics[i];
                if (uo == null || uo.slot == null) continue;
                if (uo.slot.VisionType == NightVisionType.Intensifier || uo.slot.VisionType == NightVisionType.Thermal || uo.slot.IsLinkedNightSight)
                {
                    StripGreenNvdPostProcessing(uo);
                    if (T14Config.ShowTvdCrosshairGui.Value) HideDonorReticle(uo);
                    ConfigureMonochromeThermalSlot(uo.slot, bwThermalMat, gunnerFovs);
                }
            }

            // 4. Faster modern electric turret drive & -7/+15 deg gun elevation
            AimablePlatform[] platforms = GetComponentsInChildren<AimablePlatform>(true);
            for (int i = 0; i < platforms.Length; i++)
            {
                AimablePlatform ap = platforms[i];
                if (ap == null) continue;
                string n = (ap.Name + " " + (ap.Transform != null ? ap.Transform.name : "")).ToLowerInvariant();
                if (n.IndexOf("turret") >= 0)
                {
                    ap.SpeedPowered = Mathf.Max(ap.SpeedPowered, 40f);
                }
                else if (n.IndexOf("gun") >= 0 || n.IndexOf("mantlet") >= 0)
                {
                    ap.SpeedPowered = Mathf.Max(ap.SpeedPowered, 20f);
                    if (ap.LocalEulerLimits.x < 0f && ap.LocalEulerLimits.x > -7f)
                        ap.LocalEulerLimits = new Vector2(-7f, Mathf.Max(ap.LocalEulerLimits.y, 15f));
                    else if (ap.LocalEulerLimits.y > 0f && ap.LocalEulerLimits.y < 7f)
                        ap.LocalEulerLimits = new Vector2(Mathf.Min(ap.LocalEulerLimits.x, -15f), 7f);
                }
                else if (n.IndexOf("nsvt") >= 0 || n.IndexOf("roof") >= 0 || n.IndexOf("mg") >= 0 || n.IndexOf("rws") >= 0 || n.IndexOf("cupola") >= 0 || n.IndexOf("comm") >= 0)
                {
                    ap.SpeedPowered = Mathf.Max(ap.SpeedPowered, 90f);
                    ap.Stabilized = true;
                }
            }

            // 5. Upgrade all CameraSlots (Gunner TVD + Commander Panoramic RWS TVD!)
            CameraSlot[] slots = GetComponentsInChildren<CameraSlot>(true);
            int thermalsUpgraded = 0;
            StringBuilder slotLog = new StringBuilder();
            for (int i = 0; i < slots.Length; i++)
            {
                CameraSlot slot = slots[i];
                if (slot == null || slot.IsExterior) continue;

                if (slotLog.Length > 0) slotLog.Append(", ");
                slotLog.Append(slot.name);

                slot.NightSightAtNightOnly = false;
                string sn = slot.name.ToLowerInvariant();
                bool isGunner = (slot == gunnerDaySlot || slot == GunnerThermalSlot ||
                    (gunnerDaySlot != null && slot == gunnerDaySlot.LinkedNightSight) ||
                    sn.IndexOf("gunner") >= 0 || sn.IndexOf("1g42") >= 0 || sn.IndexOf("tpn") >= 0);
                bool isDriver = sn.IndexOf("driver") >= 0;
                bool isCommander = !isGunner && !isDriver &&
                    (sn.IndexOf("cmd") >= 0 || sn.IndexOf("comm") >= 0 || sn.IndexOf("tkn") >= 0 ||
                     sn.IndexOf("cupola") >= 0 || sn.IndexOf("periscope") >= 0 || sn.IndexOf("roof") >= 0 ||
                     sn.IndexOf("nsvt") >= 0 || sn.IndexOf("rws") >= 0 || sn.IndexOf("bino") >= 0 ||
                     CommanderRwsSlot == null);

                if (isCommander)
                {
                    // Commander Panoramic CITV / RWS 12.7mm Kord Sight (T-90M PKP-style TVD + 4-stage zoom!)
                    if (CommanderRwsSlot == null || !slot.IsLinkedNightSight) CommanderRwsSlot = slot;
                    slot.DefaultFov = rwsFovs[0];
                    slot.OtherFovs = new float[] { rwsFovs[1], rwsFovs[2], rwsFovs[3] };
                    slot.WrapFovLevels = false;
                    slot.WrapFovLevels = false;
                    slot.BaseBlur = 0f;
                    slot.VibrationPreBlur = false;
                    slot.CanToggleFlirPolarity = true;
                    slot.OverrideFLIRResolution = true;
                    slot.FLIRWidth = 800;
                    slot.FLIRHeight = 450;
                    slot.ZoomInAudioEvent = "event:/Effects/Optic/Optic_Zoom_In";
                    slot.ZoomOutAudioEvent = "event:/Effects/Optic/Optic_Zoom_Out";
                    if (bwThermalMat != null) slot.FLIRBlitMaterialOverride = bwThermalMat;

                    if (T14Config.ShowTvdCrosshairGui.Value)
                    {
                        HideDonorReticle(slot.PairedOptic);
                        if (slot.LinkedNightSight != null) HideDonorReticle(slot.LinkedNightSight.PairedOptic);
                    }
                }

                if (slot.VisionType == NightVisionType.Intensifier || slot.VisionType == NightVisionType.Thermal || slot.IsLinkedNightSight)
                {
                    float[] fovs = isCommander ? rwsFovs : gunnerFovs;
                    ConfigureMonochromeThermalSlot(slot, bwThermalMat, fovs);
                    if (!isCommander && GunnerThermalSlot == null) GunnerThermalSlot = slot;
                    thermalsUpgraded++;
                }
                if (slot.LinkedNightSight != null)
                {
                    float[] fovs = isCommander ? rwsFovs : gunnerFovs;
                    ConfigureMonochromeThermalSlot(slot.LinkedNightSight, bwThermalMat, fovs);
                    if (!isCommander && GunnerThermalSlot == null) GunnerThermalSlot = slot.LinkedNightSight;
                    thermalsUpgraded++;
                }

                // Clear T-14 turret shell cleanly for gunner & commander/RWS optics
                if (TurretAnchor != null && slot.transform != null &&
                    slot.transform != transform && slot.transform != _turretBone && slot.transform != _gunBone &&
                    !isDriver)
                {
                    Vector3 rel = TurretAnchor.InverseTransformPoint(slot.transform.position);
                    if (isCommander)
                    {
                        // Mount panoramic RWS/CITV camera directly in front of the real glass window (tex=3: X=0.39, Y=1.41, Z=-1.00)
                        slot.transform.position = TurretAnchor.TransformPoint(RWS_RIG_LOCAL + RWS_OPTIC_IN_RIG);
                    }
                    else if (rel.y > 0.1f && rel.y < 1.95f && rel.z < 1.28f && Mathf.Abs(rel.x) < 1.45f)
                    {
                        slot.transform.position = TurretAnchor.TransformPoint(new Vector3(-0.66f, 0.69f, 1.05f));
                    }
                }
            }

            // 6. Build full native, SELECTABLE 12.7mm Kord RWS weapon (WeaponSystemRole.RoofGun, NOT Coax!)
            //    with its own stabilized 360-deg Yaw/Pitch AimablePlatforms, dedicated RWS FCS, AmmoRack, and PKP Day+TVD sights!
            if (CommanderRwsSlot == null && TurretAnchor != null)
            {
                CreateCustomCommanderRwsSystem(bwThermalMat, rwsFovs);
                thermalsUpgraded++;
            }

            // Always remove donor coaxial MG & relocate Commander pop-up hatch camera onto the hull's far-right hatch!
            RemoveCoaxWeapon();
            RelocateCommanderHatchCamera();

            // Align 3UBK25 Sokol-V ATGM guidance beam proxy strictly to active gunner sight crosshair (zero parallax/offset!)
            if (MainWeapon != null && MainWeapon.GuidanceUnit != null)
            {
                if (_atgmAimProxy == null)
                {
                    GameObject proxyGo = new GameObject("T14_AtgmAimProxy");
                    Transform pParent = (GunnerDaySlot != null) ? GunnerDaySlot.transform : TurretAnchor;
                    if (pParent != null) proxyGo.transform.SetParent(pParent, false);
                    proxyGo.transform.localPosition = Vector3.zero;
                    proxyGo.transform.localRotation = Quaternion.identity;
                    _atgmAimProxy = proxyGo.transform;
                }
                MainWeapon.GuidanceUnit.AimElement = _atgmAimProxy;
                MainWeapon.GuidanceUnit.ResetAimOnLaunch = false;
                MainWeapon.FireWhileGuidingMissile = true;
                if (!_hookedMainFired)
                {
                    _hookedMainFired = true;
                    MainWeapon.Fired += OnMainWeaponFired;
                }
                MelonLogger.Msg("[T14Armata][ATGM] Aligned 3UBK25 Sokol-V AimElement to crosshair + enabled IR Top-Attack FnF ('J' toggle).");
            }

            // Disable donor TPN-3 shutter cover if present
            Transform[] allTr = GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < allTr.Length; i++)
            {
                if (allTr[i] != null && allTr[i].name.IndexOf("optic cover", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    allTr[i].gameObject.SetActive(false);
                }
            }

            MelonLogger.Msg("[T14Armata] Upgraded " + thermalsUpgraded + " thermal channel(s) (6x-52x zoom, linear B&W) + Selectable RWS ready (weapon=" +
                (RoofWeapon != null ? "12.7mm Kord RWS" : "fallback") + ", slot=" + (CommanderRwsSlot != null ? CommanderRwsSlot.name : "none") + ").");
        }

        private void CreateCustomCommanderRwsSystem(Material bwThermalMat, float[] rwsFovs)
        {
            try
            {
                NwhChassis chassis = GetComponent<NwhChassis>();

                // 1. Stabilized 360-deg Roof RWS Yaw + Pitch AimablePlatforms centered on T-14's real rear-right CRWS pedestal!
                GameObject rwsRootGo = new GameObject("T14_RWS_Rig");
                rwsRootGo.transform.SetParent(TurretAnchor, false);
                rwsRootGo.transform.localPosition = RWS_RIG_LOCAL;
                rwsRootGo.transform.localRotation = Quaternion.identity;

                GameObject yawGo = new GameObject("T14_RWS_Yaw");
                yawGo.SetActive(false);
                yawGo.transform.SetParent(rwsRootGo.transform, false);
                yawGo.transform.localPosition = Vector3.zero;
                yawGo.transform.localRotation = Quaternion.identity;

                AimablePlatform yawPlat = yawGo.AddComponent<AimablePlatform>();
                yawPlat.Name = "RWS Traverse";
                yawPlat.Transform = yawGo.transform;
                yawPlat.Axis = EnumHelpers.Axis3.Y;
                yawPlat.LocalEulerLimits = new Vector2(-180f, 180f);
                yawPlat.SpeedPowered = 95f;
                yawPlat.SpeedUnpowered = 45f;
                yawPlat.Stabilized = true;
                yawPlat.Chassis = chassis;
                yawPlat.HitZones = new GHPC.Equipment.DestructibleComponent[0];

                GameObject pitchGo = new GameObject("T14_RWS_Pitch");
                pitchGo.SetActive(false);
                pitchGo.transform.SetParent(yawGo.transform, false);
                pitchGo.transform.localPosition = Vector3.zero;
                pitchGo.transform.localRotation = Quaternion.identity;

                AimablePlatform pitchPlat = pitchGo.AddComponent<AimablePlatform>();
                pitchPlat.Name = "RWS Elevation";
                pitchPlat.Transform = pitchGo.transform;
                pitchPlat.Axis = EnumHelpers.Axis3.X;
                pitchPlat.LocalEulerLimits = new Vector2(-60f, 15f);
                pitchPlat.SpeedPowered = 70f;
                pitchPlat.SpeedUnpowered = 35f;
                pitchPlat.Stabilized = true;
                pitchPlat.ParentPlatform = yawPlat;
                pitchPlat.Chassis = chassis;
                pitchPlat.HitZones = new GHPC.Equipment.DestructibleComponent[0];

                // 2. PKP RWS Day TV + Monochrome B&W TVD CameraSlots aligned right at the real CITV optic glass window!
                GameObject rwsDayGo = new GameObject("T14_PKP_RWS_Day");
                rwsDayGo.SetActive(false);
                rwsDayGo.transform.SetParent(pitchGo.transform, false);
                rwsDayGo.transform.localPosition = RWS_OPTIC_IN_RIG;
                rwsDayGo.transform.localRotation = Quaternion.identity;

                GameObject rwsTvdGo = new GameObject("T14_PKP_RWS_TVD");
                rwsTvdGo.SetActive(false);
                rwsTvdGo.transform.SetParent(rwsDayGo.transform, false);
                rwsTvdGo.transform.localPosition = Vector3.zero;
                rwsTvdGo.transform.localRotation = Quaternion.identity;

                CameraSlot tvdSlot = rwsTvdGo.AddComponent<CameraSlot>();
                tvdSlot.IsExterior = false;
                tvdSlot.AllowFreeLook = false;
                tvdSlot.AllowFreeZoom = false;
                tvdSlot.DirectAttachOnly = false;
                tvdSlot.ZeroScaleItems = new Transform[0];
                tvdSlot.ExclusiveItems = new GameObject[0];
                tvdSlot.ExclusiveWeapons = new WeaponSystem[0];
                if (CameraSlotUsableWeaponField != null) CameraSlotUsableWeaponField.SetValue(tvdSlot, true);
                if (CameraSlotUsableDamageField != null) CameraSlotUsableDamageField.SetValue(tvdSlot, true);
                ConfigureMonochromeThermalSlot(tvdSlot, bwThermalMat, rwsFovs);

                CameraSlot daySlot = rwsDayGo.AddComponent<CameraSlot>();
                daySlot.IsExterior = false;
                daySlot.AllowFreeLook = false;
                daySlot.AllowFreeZoom = false;
                daySlot.DirectAttachOnly = false;
                daySlot.ZeroScaleItems = new Transform[0];
                daySlot.ExclusiveItems = new GameObject[0];
                daySlot.ExclusiveWeapons = new WeaponSystem[0];
                if (CameraSlotUsableWeaponField != null) CameraSlotUsableWeaponField.SetValue(daySlot, true);
                if (CameraSlotUsableDamageField != null) CameraSlotUsableDamageField.SetValue(daySlot, true);
                daySlot.VisionType = NightVisionType.None;
                daySlot.NightSightAtNightOnly = false;
                daySlot.LinkedNightSight = tvdSlot;
                daySlot.DefaultFov = rwsFovs[0];
                daySlot.OtherFovs = new float[] { rwsFovs[1], rwsFovs[2], rwsFovs[3] };
                daySlot.WrapFovLevels = false;
                daySlot.WrapFovLevels = false;
                daySlot.BaseBlur = 0f;
                daySlot.VibrationPreBlur = false;
                daySlot.CanToggleFlirPolarity = true;
                daySlot.ZoomInAudioEvent = "event:/Effects/Optic/Optic_Zoom_In";
                daySlot.ZoomOutAudioEvent = "event:/Effects/Optic/Optic_Zoom_Out";

                // 3. Dedicated RWS FireControlSystem (drives yawPlat & pitchPlat cleanly with mouse + LRF!)
                GameObject rwsFcsGo = new GameObject("T14_Kord_RWS_FCS");
                rwsFcsGo.SetActive(false);
                rwsFcsGo.transform.SetParent(pitchGo.transform, false);
                rwsFcsGo.transform.localPosition = Vector3.zero;
                rwsFcsGo.transform.localRotation = Quaternion.identity;

                FireControlSystem rwsFcs = rwsFcsGo.AddComponent<FireControlSystem>();
                rwsFcs.ReferenceTransform = pitchGo.transform;
                rwsFcs.LaserOrigin = pitchGo.transform;
                rwsFcs.LaserAim = LaserAimMode.Reference;
                rwsFcs.MaxLaserRange = 3000f;
                rwsFcs.RegisteredRangeLimits = new Vector2(50f, 3000f);
                rwsFcs.RangeStep = 50;
                rwsFcs.RangeGranularity = 5;
                rwsFcs.DisplayRangeIncrement = 5;
                rwsFcs.TurretPlatform = yawPlat;
                rwsFcs.Mounts = new AimablePlatform[] { yawPlat, pitchPlat };
                rwsFcs.GatedAimablePlatforms = new AimablePlatform[0];
                rwsFcs.LinkedWeaponSystems = new WeaponSystem[0];
                rwsFcs.WeaponAuthoritative = false;
                rwsFcs.SuperelevateWeapon = true;
                rwsFcs.SuperleadWeapon = true;
                rwsFcs.DynamicLead = true;
                rwsFcs.CurrentStabMode = StabilizationMode.Vector;
                rwsFcs.FireGateAngle = 15f;
                rwsFcs.ManualModeTriggers = new FcsManualModeStartTrigger[0];
                rwsFcs.AutoModeTriggers = new FcsManualModeCancelTrigger[0];

                // 4. Real Selectable 12.7mm Kord RWS WeaponSystem (Role = RoofGun, cloned cleanly from CoaxWeapon!)
                WeaponSystem rwsWeapon = null;
                if (RoofWeapon == null && CoaxWeapon != null && _cachedKordClip != null && _cachedKordAmmo != null)
                {
                    bool prevCoaxActive = CoaxWeapon.gameObject.activeSelf;
                    CoaxWeapon.gameObject.SetActive(false);
                    GameObject rwsWepGo = UnityEngine.Object.Instantiate(CoaxWeapon.gameObject, pitchGo.transform, false);
                    CoaxWeapon.gameObject.SetActive(prevCoaxActive);

                    rwsWepGo.name = "T14_Kord_RWS_Weapon";
                    rwsWepGo.transform.localPosition = Vector3.zero;
                    rwsWepGo.transform.localRotation = Quaternion.identity;
                    rwsWepGo.transform.localScale = Vector3.one;

                    Collider[] cols = rwsWepGo.GetComponentsInChildren<Collider>(true);
                    for (int i = 0; i < cols.Length; i++) UnityEngine.Object.DestroyImmediate(cols[i]);
                    AarVisual[] avs = rwsWepGo.GetComponentsInChildren<AarVisual>(true);
                    for (int i = 0; i < avs.Length; i++) UnityEngine.Object.DestroyImmediate(avs[i]);
                    MeshRenderer[] mrs = rwsWepGo.GetComponentsInChildren<MeshRenderer>(true);
                    for (int i = 0; i < mrs.Length; i++) UnityEngine.Object.DestroyImmediate(mrs[i]);
                    GHPC.Equipment.DestructibleComponent[] dcs = rwsWepGo.GetComponentsInChildren<GHPC.Equipment.DestructibleComponent>(true);
                    for (int i = 0; i < dcs.Length; i++) UnityEngine.Object.DestroyImmediate(dcs[i]);

                    GameObject muzzleGo = new GameObject("T14_RWS_Muzzle");
                    muzzleGo.transform.SetParent(rwsWepGo.transform, false);
                    muzzleGo.transform.localPosition = RWS_MUZZLE_IN_RIG;
                    muzzleGo.transform.localRotation = Quaternion.identity;

                    GameObject rackGo = new GameObject("T14_Kord_RWS_Rack");
                    rackGo.SetActive(false);
                    rackGo.transform.SetParent(rwsWepGo.transform, false);
                    GHPC.Weapons.AmmoRack rwsRack = rackGo.AddComponent<GHPC.Weapons.AmmoRack>();
                    rwsRack.Name = "Kord RWS 12.7mm Ammo Box";
                    rwsRack.ClipCapacity = 3;
                    rwsRack.UseVisibleRounds = false;
                    rwsRack.UseFixedAmmoLoad = true;
                    rwsRack.ManualSlotSetup = false;
                    rwsRack.ExposedRack = false;
                    if (AmmoRackClipTypesField != null)
                        AmmoRackClipTypesField.SetValue(rwsRack, new AmmoType.AmmoClip[] { _cachedKordClip });
                    if (AmmoRackInitialCountsField != null)
                        AmmoRackInitialCountsField.SetValue(rwsRack, new int[] { 2 });
                    rackGo.SetActive(true);

                    rwsWeapon = rwsWepGo.GetComponent<WeaponSystem>();
                    if (rwsWeapon != null)
                    {
                        rwsWeapon.BarrelHitZone = null;
                        rwsWeapon.BreechHitZone = null;
                        rwsWeapon.GuidanceUnit = null;
                        rwsWeapon.FCS = rwsFcs;
                        if (WeaponMuzzleField != null) WeaponMuzzleField.SetValue(rwsWeapon, muzzleGo.transform);

                        if (rwsWeapon.MuzzleEffects != null)
                        {
                            for (int i = 0; i < rwsWeapon.MuzzleEffects.Length; i++)
                            {
                                if (rwsWeapon.MuzzleEffects[i] != null)
                                {
                                    rwsWeapon.MuzzleEffects[i].transform.SetParent(muzzleGo.transform, false);
                                    rwsWeapon.MuzzleEffects[i].transform.localPosition = Vector3.zero;
                                    rwsWeapon.MuzzleEffects[i].transform.localRotation = Quaternion.identity;
                                }
                            }
                        }
                        if (rwsWeapon.MuzzleEffectsSnow != null)
                        {
                            for (int i = 0; i < rwsWeapon.MuzzleEffectsSnow.Length; i++)
                            {
                                if (rwsWeapon.MuzzleEffectsSnow[i] != null)
                                {
                                    rwsWeapon.MuzzleEffectsSnow[i].transform.SetParent(muzzleGo.transform, false);
                                    rwsWeapon.MuzzleEffectsSnow[i].transform.localPosition = Vector3.zero;
                                    rwsWeapon.MuzzleEffectsSnow[i].transform.localRotation = Quaternion.identity;
                                }
                            }
                        }

                        if (_gunCodexKordRws == null)
                        {
                            _gunCodexKordRws = ScriptableObject.CreateInstance<WeaponSystemCodexScriptable>();
                            _gunCodexKordRws.name = "T14_Kord_127_RWS";
                            _gunCodexKordRws.FriendlyName = "12.7mm Kord RWS";
                            _gunCodexKordRws.CaliberMm = 12.7f;
                            _gunCodexKordRws.hideFlags = HideFlags.DontUnloadUnusedAsset;
                            if (WeaponCodexField != null)
                            {
                                WeaponSystemCodexScriptable orig = WeaponCodexField.GetValue(CoaxWeapon) as WeaponSystemCodexScriptable;
                                if (orig != null) _gunCodexKordRws.Type = orig.Type;
                            }
                        }
                        if (WeaponCodexField != null && _gunCodexKordRws != null)
                            WeaponCodexField.SetValue(rwsWeapon, _gunCodexKordRws);

                        AmmoFeed rwsFeed = rwsWepGo.GetComponent<AmmoFeed>();
                        if (rwsFeed != null)
                        {
                            rwsFeed.ReadyRack = rwsRack;
                            rwsFeed.HumanLoaded = false;
                            rwsFeed.Autoloader = null;
                            rwsFeed.Carousel = null;
                            rwsWeapon.Feed = rwsFeed;
                        }

                        rwsFcs.LinkedWeaponSystems = new WeaponSystem[] { rwsWeapon };
                    }

                    yawGo.SetActive(true);
                    pitchGo.SetActive(true);
                    rwsFcsGo.SetActive(true);
                    rwsWepGo.SetActive(true);

                    try
                    {
                        if (AimableUnitField != null && UnitComp != null)
                        {
                            AimableUnitField.SetValue(yawPlat, UnitComp);
                            AimableUnitField.SetValue(pitchPlat, UnitComp);
                        }
                        // Disable automatic AimablePlatform.doUpdate() so HandleCommanderRwsControls drives smooth 360-deg mouse slew with zero snap-back!
                        yawPlat.DisableAiming();
                        pitchPlat.DisableAiming();
                        yawPlat.SetPowerActive(true);
                        pitchPlat.SetPowerActive(true);
                    }
                    catch { }

                    if (rwsWeapon != null)
                    {
                        daySlot.ExclusiveWeapons = new WeaponSystem[] { rwsWeapon };
                        tvdSlot.ExclusiveWeapons = new WeaponSystem[] { rwsWeapon };

                        if (MainWeapon != null)
                        {
                            WeaponSystem[] gunnerWeps = new WeaponSystem[] { MainWeapon };
                            if (GunnerDaySlot != null) GunnerDaySlot.ExclusiveWeapons = gunnerWeps;
                            if (GunnerThermalSlot != null) GunnerThermalSlot.ExclusiveWeapons = gunnerWeps;
                        }
                    }

                    rwsTvdGo.SetActive(true);
                    rwsDayGo.SetActive(true);

                    RoofWeapon = rwsWeapon;
                    RwsFcs = rwsFcs;
                    RwsYawPlatform = yawPlat;
                    RwsPitchPlatform = pitchPlat;
                    CommanderRwsSlot = daySlot;

                    if (rwsWeapon != null)
                    {
                        WeaponSystemInfo rwsInfo = new WeaponSystemInfo();
                        rwsInfo.Name = "12.7mm Kord RWS";
                        rwsInfo.Role = WeaponSystemRole.RoofGun;
                        rwsInfo.Weapon = rwsWeapon;
                        rwsInfo.FCS = rwsFcs;
                        RwsWeaponInfo = rwsInfo;

                        WeaponsManager wm = GetComponent<WeaponsManager>();
                        if (wm != null && wm.Weapons != null)
                        {
                            List<WeaponSystemInfo> wList = new List<WeaponSystemInfo>(wm.Weapons);
                            wList.Add(rwsInfo);
                            wm.Weapons = wList.ToArray();
                        }

                        // Add ONLY to Gunner's WeaponsModule (the player's active CrewBrain!) — NEVER to Commander!
                        // Adding to Commander caused CameraManager.RepopulateValidSlots() to run UpdateWeaponExclusions(RwsWeapon)
                        // AFTER Gunner's UpdateWeaponExclusions(MainWeapon), locking out 1G42 Gunner Sight!
                        CrewManager cm = GetComponentInChildren<CrewManager>(true);
                        if (cm != null)
                        {
                            try
                            {
                                ICrewBrain gunnerBrain = cm.GetCrewBrain(CrewPosition.Gunner);
                                if (gunnerBrain != null && gunnerBrain.WeaponsModule != null && gunnerBrain.WeaponsModule.Weapons != null)
                                {
                                    if (!gunnerBrain.WeaponsModule.Weapons.Contains(rwsInfo))
                                    {
                                        gunnerBrain.WeaponsModule.Weapons.Add(rwsInfo);
                                    }
                                    if (MainWeaponInfo != null)
                                    {
                                        gunnerBrain.WeaponsModule.ActiveWeapon = MainWeaponInfo;
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                }
                else
                {
                    yawGo.SetActive(true);
                    pitchGo.SetActive(true);
                    rwsFcsGo.SetActive(true);
                    rwsTvdGo.SetActive(true);
                    rwsDayGo.SetActive(true);
                    RwsFcs = rwsFcs;
                    RwsYawPlatform = yawPlat;
                    RwsPitchPlatform = pitchPlat;
                    CommanderRwsSlot = daySlot;
                }

                // Safely preserve ALL existing Unit camera slots (1G42 Gunner Day + Exterior + etc.) and append T14_PKP_RWS_Day!
                if (UnitComp != null && UnitDesignatedSlotsField != null)
                {
                    CameraSlot[] existing = UnitDesignatedSlotsField.GetValue(UnitComp) as CameraSlot[];
                    List<CameraSlot> list = new List<CameraSlot>();
                    if (existing != null && existing.Length > 0)
                    {
                        for (int i = 0; i < existing.Length; i++)
                        {
                            if (existing[i] != null && !list.Contains(existing[i])) list.Add(existing[i]);
                        }
                    }
                    else
                    {
                        CameraSlot[] allOnUnit = GetComponentsInChildren<CameraSlot>(true);
                        for (int i = 0; i < allOnUnit.Length; i++)
                        {
                            CameraSlot s = allOnUnit[i];
                            if (s != null && !s.IsLinkedNightSight && !list.Contains(s)) list.Add(s);
                        }
                    }

                    // Ensure GunnerDaySlot is ALWAYS first so interior view defaults to 1G42 / Irbis-K Gunner Sight!
                    if (GunnerDaySlot != null)
                    {
                        list.Remove(GunnerDaySlot);
                        list.Insert(0, GunnerDaySlot);
                    }
                    if (!list.Contains(daySlot)) list.Add(daySlot);

                    CameraSlot[] updated = list.ToArray();
                    UnitDesignatedSlotsField.SetValue(UnitComp, updated);

                    if (CameraManager.Instance != null &&
                        PlayerInput.Instance != null && PlayerInput.Instance.CurrentPlayerUnit == UnitComp)
                    {
                        if (CameraManagerRescanMethod != null)
                        {
                            CameraManagerRescanMethod.Invoke(CameraManager.Instance, new object[] { updated });
                        }
                        if (CameraManagerUpdateExclMethod != null && MainWeapon != null)
                        {
                            CameraManagerUpdateExclMethod.Invoke(CameraManager.Instance, new object[] { MainWeapon });
                        }
                    }

                    if (GunnerDaySlot != null) GunnerDaySlot.SetUsableByWeapon(true);
                    if (GunnerThermalSlot != null) GunnerThermalSlot.SetUsableByWeapon(true);
                    daySlot.SetUsableByWeapon(false);
                    tvdSlot.SetUsableByWeapon(false);

                    StringBuilder dlog = new StringBuilder();
                    for (int i = 0; i < updated.Length; i++)
                    {
                        if (i > 0) dlog.Append(", ");
                        dlog.Append(updated[i].name + "(avail=" + updated[i].IsAvailable + ",ext=" + updated[i].IsExterior + ")");
                    }
                    MelonLogger.Msg("[T14Armata][RWS] Designated slots: [" + dlog.ToString() + "]");
                }

                MelonLogger.Msg("[T14Armata][RWS] Built selectable native 12.7mm Kord RWS (Role=RoofGun, press Next Weapon or 'V', Day/TVD='N', HK='T').");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata][RWS] CreateCustomCommanderRwsSystem warning: " + ex);
            }
        }

        private void RelocateCommanderHatchCamera()
        {
            if (_hullAnchor == null) return;
            try
            {
                CameraSlot[] allSlots = GetComponentsInChildren<CameraSlot>(true);
                for (int i = 0; i < allSlots.Length; i++)
                {
                    CameraSlot cs = allSlots[i];
                    if (cs == null) continue;
                    if (!cs.IsExterior)
                    {
                        cs.WrapFovLevels = false;
                        continue;
                    }
                    string cn = cs.name.ToLowerInvariant();
                    if (cn.IndexOf("commander") >= 0 || cn.IndexOf("head") >= 0 || cn.IndexOf("cupola") >= 0)
                    {
                        LateFollow lf = cs.GetComponent<LateFollow>();
                        if (lf != null) lf.enabled = false;
                        cs.transform.SetParent(_hullAnchor, false);
                        cs.transform.localPosition = _commanderHatchOffset;
                        cs.transform.localRotation = Quaternion.identity;
                        cs.AllowFreeLook = true;
                        MelonLogger.Msg("[T14Armata] Relocated exterior '" + cs.name + "' to right-side hull hatch: " + _commanderHatchOffset);
                    }
                }
            }
            catch { }
        }

        private void RemoveCoaxWeapon()
        {
            try
            {
                WeaponsManager wm = GetComponent<WeaponsManager>();
                if (wm != null && wm.Weapons != null)
                {
                    List<WeaponSystemInfo> kept = new List<WeaponSystemInfo>();
                    for (int i = 0; i < wm.Weapons.Length; i++)
                    {
                        WeaponSystemInfo wsi = wm.Weapons[i];
                        if (wsi == null) continue;
                        if (wsi.Role == WeaponSystemRole.Coaxial || (CoaxWeapon != null && wsi.Weapon == CoaxWeapon)) continue;
                        kept.Add(wsi);
                    }
                    wm.Weapons = kept.ToArray();
                }

                CrewManager cm = GetComponentInChildren<CrewManager>(true);
                if (cm != null)
                {
                    CrewPosition[] positions = (CrewPosition[])Enum.GetValues(typeof(CrewPosition));
                    for (int p = 0; p < positions.Length; p++)
                    {
                        try
                        {
                            ICrewBrain brain = cm.GetCrewBrain(positions[p]);
                            if (brain != null && brain.WeaponsModule != null && brain.WeaponsModule.Weapons != null)
                            {
                                List<WeaponSystemInfo> bw = brain.WeaponsModule.Weapons;
                                for (int i = bw.Count - 1; i >= 0; i--)
                                {
                                    if (bw[i] != null && (bw[i].Role == WeaponSystemRole.Coaxial || (CoaxWeapon != null && bw[i].Weapon == CoaxWeapon)))
                                    {
                                        if (brain.WeaponsModule.ActiveWeapon == bw[i] && MainWeaponInfo != null)
                                            brain.WeaponsModule.ActiveWeapon = MainWeaponInfo;
                                        bw.RemoveAt(i);
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                }

                if (MainWeapon != null)
                {
                    WeaponSystem[] gunnerWeps = new WeaponSystem[] { MainWeapon };
                    if (GunnerDaySlot != null) GunnerDaySlot.ExclusiveWeapons = gunnerWeps;
                    if (GunnerThermalSlot != null) GunnerThermalSlot.ExclusiveWeapons = gunnerWeps;
                }

                if (CoaxWeapon != null)
                {
                    CoaxWeapon.enabled = false;
                    CoaxWeapon.gameObject.SetActive(false);
                    CoaxWeapon = null;
                }
                MelonLogger.Msg("[T14Armata] Removed coaxial 7.62mm PKTM weapon (RWS 12.7mm Kord remains active).");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata] RemoveCoaxWeapon warning: " + ex);
            }
        }

        private static void HideDonorReticle(UsableOptic optic)
        {
            if (optic == null) return;
            try
            {
                if (optic.reticleMesh != null) optic.reticleMesh.gameObject.SetActive(false);
                PostMeshComp[] posts = optic.GetComponentsInChildren<PostMeshComp>(true);
                for (int i = 0; i < posts.Length; i++)
                {
                    if (posts[i] != null) posts[i].gameObject.SetActive(false);
                }
            }
            catch { }
        }

        private static void StripGreenNvdPostProcessing(UsableOptic optic)
        {
            if (optic == null) return;
            if (optic.post != null)
            {
                optic.post.enabled = false;
                optic.post.weight = 0f;
                optic.post = null;
            }
            if (optic.AltNightPost != null)
            {
                optic.AltNightPost.enabled = false;
                optic.AltNightPost.weight = 0f;
                optic.AltNightPost = null;
            }
            if (optic.postAdditional != null)
            {
                for (int i = 0; i < optic.postAdditional.Length; i++)
                {
                    if (optic.postAdditional[i] != null)
                    {
                        optic.postAdditional[i].enabled = false;
                        optic.postAdditional[i].weight = 0f;
                    }
                }
                optic.postAdditional = new PostProcessVolume[0];
            }

            PostProcessVolume[] vols = optic.GetComponentsInChildren<PostProcessVolume>(true);
            for (int i = 0; i < vols.Length; i++)
            {
                if (vols[i] == null) continue;
                if (vols[i].gameObject.name.IndexOf("FLIR", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                vols[i].enabled = false;
                vols[i].weight = 0f;
            }
        }

        private static void ConfigureMonochromeThermalSlot(CameraSlot slot, Material bwThermalMat, float[] fovs)
        {
            if (slot == null) return;

            slot.VisionType = NightVisionType.Thermal;
            slot.NightSightAtNightOnly = false;
            slot.OverrideFLIRResolution = true;
            slot.FLIRWidth = 960;
            slot.FLIRHeight = 540;
            slot.FLIRFilterMode = FilterMode.Bilinear;
            slot.DoMechanicalFLIR = false;
            slot.BaseBlur = 0f;
            slot.VibrationPreBlur = false;
            slot.VibrationShakeMultiplier = 0.20f;
            slot.CanToggleFlirPolarity = true;
            slot.WrapFovLevels = false;
            slot.ZoomInAudioEvent = "event:/Effects/Optic/Optic_Zoom_In";
            slot.ZoomOutAudioEvent = "event:/Effects/Optic/Optic_Zoom_Out";

            if (bwThermalMat != null)
            {
                slot.FLIRBlitMaterialOverride = bwThermalMat;
            }

            if (fovs != null && fovs.Length >= 1)
            {
                slot.DefaultFov = fovs[0];
                if (fovs.Length > 1)
                {
                    float[] others = new float[fovs.Length - 1];
                    for (int i = 1; i < fovs.Length; i++) others[i - 1] = fovs[i];
                    slot.OtherFovs = others;
                }
            }

            if (CameraSlotPolarityField != null)
            {
                CameraSlotPolarityField.SetValue(slot, T14Config.ThermalDefaultBlackHot.Value);
            }

            PostProcessVolume[] slotVols = slot.GetComponentsInChildren<PostProcessVolume>(true);
            for (int i = 0; i < slotVols.Length; i++)
            {
                if (slotVols[i] == null) continue;
                if (slotVols[i].gameObject.name.IndexOf("FLIR", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                slotVols[i].enabled = false;
                slotVols[i].weight = 0f;
            }

            if (slot.IsActive && FLIRCamera.Instance != null)
            {
                if (bwThermalMat != null) FLIRCamera.Instance.SetBlitMaterial(bwThermalMat);
                FLIRCamera.Instance.SetPolarity(T14Config.ThermalDefaultBlackHot.Value);
                FLIRCamera.Instance.enabled = true;
            }
        }

        private void SetupMobility()
        {
            NwhChassis chassis = GetComponent<NwhChassis>();
            _nwhChassis = chassis;
            if (chassis == null || chassis.VehicleController == null) return;

            float maxKmh = Mathf.Clamp(T14Config.MaxSpeedKmh.Value, 55f, 95f);
            float maxMs = maxKmh / 3.6f;

            // T-14 Armata true bidirectional mobility: Reverse speed == Forward speed (~78 km/h)!
            if (NwhMaxFwdSpeedField != null) NwhMaxFwdSpeedField.SetValue(chassis, maxKmh);
            if (NwhMaxRevSpeedField != null) NwhMaxRevSpeedField.SetValue(chassis, maxKmh);

            var vc = chassis.VehicleController;
            if (vc.engine != null)
            {
                vc.engine.maxPower = Mathf.Max(vc.engine.maxPower, 1350f); // 1,500+ hp A-85-3A X-12 snappy torque
                vc.engine.maxRpmChange = Mathf.Max(vc.engine.maxRpmChange, 9000f);
            }
            vc.speedLimiter = maxMs;

            if (vc.transmission != null)
            {
                var tr = vc.transmission;
                tr.reverseThrottleLimit = 1.0f;
                tr.useThrottleLimiting = false;
                tr.shiftDuration = 0.08f;
                tr.postShiftBan = 0.08f;

                // Mirror ALL forward gear ratios into reverseGears (hydro-mechanical reversible cross-drive transmission!)
                if (tr.ForwardGears != null && tr.ForwardGears.Count > 0)
                {
                    List<float> mirroredRev = new List<float>(tr.ForwardGears.Count);
                    for (int i = 0; i < tr.ForwardGears.Count; i++)
                    {
                        mirroredRev.Add(-Mathf.Abs(tr.ForwardGears[i]));
                    }
                    tr.ReverseGears = mirroredRev;
                    tr.ReconstructGearList();
                    MelonLogger.Msg("[T14Armata] Configured bidirectional cross-drive transmission: " +
                        tr.ForwardGears.Count + " fwd / " + tr.ReverseGears.Count + " rev gears, max " + maxKmh.ToString("F0") + " km/h both ways.");
                }
            }

            // Re-balance Rigidbody centerOfMass to wheel midpoint (-0.14m rear bias) so T-14 sits planted & level (zero nose-heavy rear lift!)
            try
            {
                Rigidbody rb = GetComponent<Rigidbody>();
                if (rb != null)
                {
                    _vehicleRb = rb;
                    Vector3 origCoM = rb.centerOfMass;
                    float zMin = 1e9f, zMax = -1e9f, zSum = 0f;
                    int zCnt = 0;
                    if (vc.wheels != null)
                    {
                        for (int wi = 0; wi < vc.wheels.Count; wi++)
                        {
                            var w = vc.wheels[wi];
                            if (w == null || w.wheelController == null) continue;
                            float lz = transform.InverseTransformPoint(w.wheelController.transform.position).z;
                            if (lz < zMin) zMin = lz;
                            if (lz > zMax) zMax = lz;
                            zSum += lz;
                            zCnt++;
                        }
                    }
                    float wheelMidZ = (zCnt > 0) ? (zSum / zCnt) : origCoM.z;
                    float newCoMY = Mathf.Clamp(origCoM.y, 0.35f, 0.72f);
                    float newCoMZ = wheelMidZ - 0.14f;
                    _balancedCoM = new Vector3(0f, newCoMY, newCoMZ);
                    _hasBalancedCoM = true;
                    rb.centerOfMass = _balancedCoM;
                    MelonLogger.Msg(string.Format(
                        "[T14Armata] Balanced CoM: mass={0:F0}kg wheelsZ=[{1:F2},{2:F2}] midZ={3:F2} origCoM={4} -> newCoM={5}",
                        rb.mass, (zCnt > 0 ? zMin : 0f), (zCnt > 0 ? zMax : 0f), wheelMidZ, origCoM, _balancedCoM));
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata] CoM balance warning: " + ex.Message);
            }
        }

        private void SetupAfghanitAndHud()
        {
            T14AfghanitAps aps = gameObject.GetComponent<T14AfghanitAps>();
            if (aps == null) aps = gameObject.AddComponent<T14AfghanitAps>();
            aps.Init(this, UnitComp, TurretAnchor != null ? TurretAnchor : transform,
                T14Config.AfghanitApsEnabled.Value ? T14Config.AfghanitCharges.Value : 0);
        }

        private void SetupSmokeLaunchers()
        {
            if (TurretAnchor == null) return;
            try
            {
                VehicleSmokeManager vsm = GetComponentInChildren<VehicleSmokeManager>(true);
                if (vsm == null)
                {
                    MelonLogger.Warning("[T14Armata][Smoke] Donor VehicleSmokeManager not found.");
                    return;
                }

                // Exact 3 launcher clusters measured from turret.t14mesh (2x12 rotating side pods + 1x24 left 3x8 vertical roof mortar bay = 48 smoke/aerosol grenades!)
                GameObject smokeRoot = new GameObject("T14_SmokeLaunchers");
                smokeRoot.transform.SetParent(TurretAnchor, false);
                smokeRoot.transform.localPosition = Vector3.zero;
                smokeRoot.transform.localRotation = Quaternion.identity;

                Vector3[] podCenters = new Vector3[] {
                    new Vector3(-1.045f, 1.062f, -0.805f), // Left 3x4 rotating pod (yaw -125 deg)
                    new Vector3( 0.999f, 1.062f, -0.803f)  // Right 3x4 rotating pod (yaw +135 deg)
                };
                float[] podYaws = new float[] { -125f, 135f };
                string[] podNames = new string[] { "Pod_L", "Pod_R" };

                List<VehicleSmokeManager.SmokeSlot> slotList = new List<VehicleSmokeManager.SmokeSlot>();
                // 3 fanned launch nozzles per rotating side pod (horizontal fan angles: L=-50/-34/-18, R=+18/+34/+50 deg!)
                float[] fanOffsets = new float[] { -12f, 0f, 12f };
                float[][] podHorizAngles = new float[][] {
                    new float[] { -50f, -34f, -18f },
                    new float[] {  18f,  34f,  50f }
                };
                for (int p = 0; p < podCenters.Length; p++)
                {
                    for (int f = 0; f < fanOffsets.Length; f++)
                    {
                        GameObject go = new GameObject("T14_Smoke_" + podNames[p] + "_" + f);
                        go.transform.SetParent(smokeRoot.transform, false);
                        go.transform.localPosition = podCenters[p] + new Vector3((f - 1) * 0.06f, 0.06f, 0f);
                        go.transform.localRotation = Quaternion.Euler(-24f, podYaws[p] + fanOffsets[f], 0f);

                        VehicleSmokeManager.SmokeSlot slot = new VehicleSmokeManager.SmokeSlot();
                        slot.SpawnLocation = go.transform;
                        slot.DisplayMesh = null;
                        slot.DisplayBone = null;
                        // IMPORTANT: slot.Angle is HORIZONTAL azimuth offset from TurretAnchor.forward!
                        slot.Angle = podHorizAngles[p][f];
                        slot.DisableVisualOnUse = false;
                        slot.ScaleBoneToZero = false;
                        slot.Rounds = 4;
                        slot.InitialImpulse = Vector3.zero;
                        slotList.Add(slot);
                    }
                }

                // 6 launch nozzles spanning the exact left 3x8 roof mortar bay (center=(-0.762, 0.94, -1.191), yaw=-33.02 deg, 4 rds each = 24 total!)
                // Fan across full front arc (-40..+40 deg) so the white curtain sits directly ahead of the tank!
                Vector3 bayCenter = new Vector3(-0.762f, 0.940f, -1.191f);
                Vector3 bayFwd = new Vector3(Mathf.Sin(-33.02f * Mathf.Deg2Rad), 0f, Mathf.Cos(-33.02f * Mathf.Deg2Rad));
                float[] bayOffsets = new float[] { -0.20f, -0.12f, -0.04f, 0.04f, 0.12f, 0.20f };
                float[] bayHorizAngles = new float[] { -40f, -24f, -8f, 8f, 24f, 40f };
                for (int b = 0; b < bayOffsets.Length; b++)
                {
                    GameObject go = new GameObject("T14_Smoke_RoofMortar_L_" + b);
                    go.transform.SetParent(smokeRoot.transform, false);
                    go.transform.localPosition = bayCenter + bayFwd * bayOffsets[b];
                    go.transform.localRotation = Quaternion.Euler(-26f, bayHorizAngles[b], 0f);

                    VehicleSmokeManager.SmokeSlot slot = new VehicleSmokeManager.SmokeSlot();
                    slot.SpawnLocation = go.transform;
                    slot.DisplayMesh = null;
                    slot.DisplayBone = null;
                    slot.Angle = bayHorizAngles[b];
                    slot.DisableVisualOnUse = false;
                    slot.ScaleBoneToZero = false;
                    slot.Rounds = 4;
                    slot.InitialImpulse = Vector3.zero;
                    slotList.Add(slot);
                }

                // Group 0: Left + Right 3x4 side pods (6 grenades per salvo = 4 salvos)
                // Group 1: Left 3x8 roof vertical aerosol mortar bay (6 grenades per salvo = 4 salvos)
                VehicleSmokeManager.SmokePattern grpPods = new VehicleSmokeManager.SmokePattern();
                grpPods.SmokePatternData = new VehicleSmokeManager.SmokePatternData[6];
                for (int i = 0; i < 6; i++)
                {
                    VehicleSmokeManager.SmokePatternData d = new VehicleSmokeManager.SmokePatternData();
                    d.SmokeSlotIndex = i;
                    d.TimeOffset = i * 0.07f;
                    d.ImpulseOverride = 0f;
                    grpPods.SmokePatternData[i] = d;
                }

                VehicleSmokeManager.SmokePattern grpRoof = new VehicleSmokeManager.SmokePattern();
                grpRoof.SmokePatternData = new VehicleSmokeManager.SmokePatternData[6];
                for (int i = 0; i < 6; i++)
                {
                    VehicleSmokeManager.SmokePatternData d = new VehicleSmokeManager.SmokePatternData();
                    d.SmokeSlotIndex = 6 + i;
                    d.TimeOffset = i * 0.07f;
                    d.ImpulseOverride = 0f;
                    grpRoof.SmokePatternData[i] = d;
                }

                FieldInfo hasField = AccessTools.Field(typeof(VehicleSmokeManager), "_hasSmokeLauncher");
                FieldInfo reqField = AccessTools.Field(typeof(VehicleSmokeManager), "_requiredActiveLauncherObject");
                FieldInfo slotsField = AccessTools.Field(typeof(VehicleSmokeManager), "_smokeSlots");
                FieldInfo groupsField = AccessTools.Field(typeof(VehicleSmokeManager), "_smokeGroups");
                FieldInfo fwdField = AccessTools.Field(typeof(VehicleSmokeManager), "_forwardReference");
                FieldInfo angleField = AccessTools.Field(typeof(VehicleSmokeManager), "_launchAngle");
                FieldInfo distField = AccessTools.Field(typeof(VehicleSmokeManager), "_distanceRange");
                FieldInfo prefabField = AccessTools.Field(typeof(VehicleSmokeManager), "_smokePrefab");
                FieldInfo reqBrainField = AccessTools.Field(typeof(VehicleSmokeManager), "_smokeGrenadeRequiresCrewBrain");
                FieldInfo initField = AccessTools.Field(typeof(VehicleSmokeManager), "<IsInitialized>k__BackingField");
                FieldInfo brokerField = AccessTools.Field(typeof(VehicleSmokeManager), "_unitInfoBroker");
                FieldInfo fuseField = AccessTools.Field(typeof(VehicleSmokeManager), "_fuseTime");
                FieldInfo heightField = AccessTools.Field(typeof(VehicleSmokeManager), "_height");
                FieldInfo impField = AccessTools.Field(typeof(VehicleSmokeManager), "_initalImpulse");
                FieldInfo calcField = AccessTools.Field(typeof(VehicleSmokeManager), "_calculationType");
                FieldInfo tbField = AccessTools.Field(typeof(VehicleSmokeManager), "_triggerBlockTimer");
                FieldInfo curGrpField = AccessTools.Field(typeof(VehicleSmokeManager), "_currentSmokeGroupIndex");
                FieldInfo evField = AccessTools.Field(typeof(VehicleSmokeManager), "_shootSmokeEvent");

                // Reuse an UNMODIFIED native GHPC white smoke grenade donor (prefer M1IP/M1/LEO2A2/M60A3/M2 -> M82/M257/L8A1/M76)!
                GameObject donorPrefab = null;
                VehicleSmokeManager donorVsm = null;
                string donorSource = ResolveDonorWhiteSmoke(vsm, prefabField, out donorPrefab, out donorVsm);

                if (donorPrefab != null && prefabField != null)
                {
                    prefabField.SetValue(vsm, donorPrefab);
                    if (ObjectPoolManager.Instance != null)
                    {
                        ObjectPoolManager.Instance.Register(donorPrefab, 24);
                    }
                }

                // Copy donor launcher physics & audio verbatim so the effect matches the real GHPC donor tank 1:1
                float launchAngle = 35f;
                Vector2 distRange = new Vector2(28f, 40f);
                float fuseTime = 1.5f;
                float burstHeight = 4.0f;
                float initImpulse = 20f;
                object calcType = null;
                if (donorVsm != null)
                {
                    if (angleField != null) launchAngle = (float)angleField.GetValue(donorVsm);
                    if (distField != null) distRange = (Vector2)distField.GetValue(donorVsm);
                    if (fuseField != null) fuseTime = (float)fuseField.GetValue(donorVsm);
                    if (heightField != null) burstHeight = (float)heightField.GetValue(donorVsm);
                    if (impField != null) initImpulse = (float)impField.GetValue(donorVsm);
                    if (calcField != null) calcType = calcField.GetValue(donorVsm);
                    if (evField != null)
                    {
                        string donorEv = evField.GetValue(donorVsm) as string;
                        if (!string.IsNullOrEmpty(donorEv)) evField.SetValue(vsm, donorEv);
                    }
                }

                vsm.enabled = true;
                if (hasField != null) hasField.SetValue(vsm, true);
                if (reqField != null) reqField.SetValue(vsm, null);
                if (reqBrainField != null) reqBrainField.SetValue(vsm, false);
                if (slotsField != null) slotsField.SetValue(vsm, slotList.ToArray());
                if (groupsField != null) groupsField.SetValue(vsm, new VehicleSmokeManager.SmokePattern[] { grpPods, grpRoof });
                if (fwdField != null) fwdField.SetValue(vsm, TurretAnchor);
                if (angleField != null) angleField.SetValue(vsm, launchAngle);
                if (distField != null) distField.SetValue(vsm, distRange);
                if (fuseField != null) fuseField.SetValue(vsm, fuseTime);
                if (heightField != null) heightField.SetValue(vsm, burstHeight);
                if (impField != null) impField.SetValue(vsm, (initImpulse > 0.1f) ? initImpulse : 20f);
                if (calcField != null && calcType != null) calcField.SetValue(vsm, calcType);
                if (tbField != null) tbField.SetValue(vsm, 0f);
                if (curGrpField != null) curGrpField.SetValue(vsm, 0);
                if (brokerField != null && brokerField.GetValue(vsm) == null && UnitComp != null)
                    brokerField.SetValue(vsm, UnitComp.InfoBroker);
                if (initField != null) initField.SetValue(vsm, true);

                string fxInfo = "none";
                string grFuse = "?";
                if (donorPrefab != null)
                {
                    Grenade gr = donorPrefab.GetComponent<Grenade>();
                    if (gr != null)
                    {
                        FieldInfo fxField = AccessTools.Field(typeof(Grenade), "_effectPrefab");
                        FieldInfo gfField = AccessTools.Field(typeof(Grenade), "_fuseTimeRange");
                        if (gfField != null) grFuse = gfField.GetValue(gr).ToString();
                        GameObject fxObj = (fxField != null) ? (fxField.GetValue(gr) as GameObject) : null;
                        if (fxObj != null) fxInfo = fxObj.name;
                    }
                }

                _smokeManager = vsm;
                MelonLogger.Msg("[T14Armata][Smoke] Wired 48 unmodified native donor smoke grenades (donor=" + donorSource +
                    ", prefab=" + (donorPrefab != null ? donorPrefab.name : "NULL") +
                    ", fx=" + fxInfo +
                    ", grFuse=" + grFuse +
                    ", vsmFuse=" + fuseTime.ToString("F2") + "s" +
                    ", angle=" + launchAngle.ToString("F1") + "deg" +
                    ", dist=(" + distRange.x.ToString("F0") + "," + distRange.y.ToString("F0") + ")m" +
                    ", h=" + burstHeight.ToString("F1") + "m" +
                    ", calc=" + (calcType != null ? calcType.ToString() : "default") +
                    ", slots=" + slotList.Count + ", groups=2).");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[T14Armata][Smoke] SetupSmokeLaunchers warning: " + ex.Message);
            }
        }

        private static bool IsPreferredWhiteSmokePrefabName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            if (name.IndexOf("3D6", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            if (name.IndexOf("T14_", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            return name.IndexOf("M82", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   name.IndexOf("M76", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   name.IndexOf("M257", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   name.IndexOf("L8", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   name.IndexOf("M234", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   name.IndexOf("White", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string ResolveDonorWhiteSmoke(VehicleSmokeManager selfVsm, FieldInfo prefabField, out GameObject outPrefab, out VehicleSmokeManager outVsm)
        {
            if (_cachedDonorSmokePrefab != null && _cachedDonorSmokeVsm != null)
            {
                outPrefab = _cachedDonorSmokePrefab;
                outVsm = _cachedDonorSmokeVsm;
                return _cachedDonorSmokeSource;
            }

            outPrefab = null;
            outVsm = null;
            if (prefabField == null) return "none";

            // 1. Check already-loaded native white NATO smoke dischargers in memory first (zero I/O)
            VehicleSmokeManager[] allVsm = Resources.FindObjectsOfTypeAll<VehicleSmokeManager>();
            if (allVsm != null)
            {
                for (int i = 0; i < allVsm.Length; i++)
                {
                    VehicleSmokeManager other = allVsm[i];
                    if (other == null || other == selfVsm) continue;
                    GameObject cand = prefabField.GetValue(other) as GameObject;
                    if (cand == null || !IsPreferredWhiteSmokePrefabName(cand.name)) continue;
                    outPrefab = cand;
                    outVsm = other;
                    _cachedDonorSmokePrefab = cand;
                    _cachedDonorSmokeVsm = other;
                    _cachedDonorSmokeSource = "loaded:" + other.gameObject.name;
                    return _cachedDonorSmokeSource;
                }
            }

            // 2. Load a vanilla NATO tank donor prefab directly from GHPC's UnitPrefabLookupScriptable (pure base-game asset!)
            string[] donorKeys = new string[] { "M1IP", "M1", "LEO2A2", "M60A3", "M2BRADLEY", "M2", "LEO1A4", "M60A1" };
            UnitPrefabLookupScriptable[] lookups = Resources.FindObjectsOfTypeAll<UnitPrefabLookupScriptable>();
            if (lookups != null)
            {
                for (int k = 0; k < donorKeys.Length; k++)
                {
                    string wantKey = donorKeys[k];
                    UnitPrefabLookupScriptable.UnitPrefabMetadata foundMeta = null;
                    for (int li = 0; li < lookups.Length && foundMeta == null; li++)
                    {
                        UnitPrefabLookupScriptable lu = lookups[li];
                        if (lu == null || lu.AllUnits == null) continue;
                        for (int ui = 0; ui < lu.AllUnits.Length; ui++)
                        {
                            UnitPrefabLookupScriptable.UnitPrefabMetadata m = lu.AllUnits[ui];
                            if (m != null && string.Equals(m.Name, wantKey, StringComparison.OrdinalIgnoreCase) && m.PrefabReference != null && m.PrefabReference.RuntimeKeyIsValid())
                            {
                                foundMeta = m;
                                break;
                            }
                        }
                    }
                    if (foundMeta == null) continue;

                    try
                    {
                        AsyncOperationHandle<GameObject> handle = Addressables.LoadAssetAsync<GameObject>(foundMeta.PrefabReference);
                        GameObject unitPrefab = handle.WaitForCompletion();
                        if (unitPrefab == null) continue;

                        VehicleSmokeManager dv = unitPrefab.GetComponentInChildren<VehicleSmokeManager>(true);
                        GameObject dp = (dv != null) ? (prefabField.GetValue(dv) as GameObject) : null;
                        if (dv != null && dp != null && dp.name.IndexOf("3D6", StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            // Keep handle alive so textures/shaders/audio referenced by the native smoke prefab stay resident
                            if (_hasDonorSmokeHandle) { try { Addressables.Release(_donorSmokeHandle); } catch { } }
                            _donorSmokeHandle = handle;
                            _hasDonorSmokeHandle = true;

                            outPrefab = dp;
                            outVsm = dv;
                            _cachedDonorSmokePrefab = dp;
                            _cachedDonorSmokeVsm = dv;
                            _cachedDonorSmokeSource = "addressable:" + wantKey;
                            return _cachedDonorSmokeSource;
                        }
                        try { Addressables.Release(handle); } catch { }
                    }
                    catch (Exception ex)
                    {
                        MelonLogger.Warning("[T14Armata][Smoke] Donor probe '" + wantKey + "' failed: " + ex.Message);
                    }
                }
            }

            // 3. Last-resort fallback: use unmodified donor smoke prefab from self (T-80B 3D6)
            GameObject selfPrefab = prefabField.GetValue(selfVsm) as GameObject;
            outPrefab = selfPrefab;
            outVsm = selfVsm;
            return "fallback_self:" + (selfPrefab != null ? selfPrefab.name : "NULL");
        }
    }

    public class T14AfghanitAps : MonoBehaviour
    {
        public static readonly List<T14AfghanitAps> ActiveSystems = new List<T14AfghanitAps>();
        private static readonly HashSet<int> HandledRoundIds = new HashSet<int>();
        private static readonly MethodInfo LiveRoundAddEvent = AccessTools.Method(typeof(LiveRound), "AddEvent", new Type[] { typeof(string) });
        private static readonly MethodInfo LiveRoundDoBlast = AccessTools.Method(typeof(LiveRound), "DoExplosiveBlast");
        private static readonly FieldInfo CameraSlotPolarityField = AccessTools.Field(typeof(CameraSlot), "_flirPolarity");

        public T14ArmataController Controller;
        public Unit Unit;
        public Transform TurretRef;
        public int Charges;
        public int MaxCharges;

        private int _interceptCount;
        private float _lastInterceptTime = -10f;
        private string _lastInterceptLabel = "";
        private GUIStyle _hudBoxStyle;
        private GUIStyle _hudTextStyle;
        private GUIStyle _tvdMonoStyle;
        private GUIStyle _tvdBigRangeStyle;
        private GUIStyle _tvdChipStyle;
        private GUIStyle _tvdHintStyle;

        public void Init(T14ArmataController controller, Unit unit, Transform turretRef, int charges)
        {
            Controller = controller;
            Unit = unit;
            TurretRef = turretRef;
            _interceptCount = 0;
            MaxCharges = Mathf.Max(0, charges);
            Charges = MaxCharges;
            if (MaxCharges > 0 && !ActiveSystems.Contains(this)) ActiveSystems.Add(this);
        }

        private void OnDestroy()
        {
            ActiveSystems.Remove(this);
        }

        public static void CleanupDead()
        {
            HandledRoundIds.Clear();
            for (int i = ActiveSystems.Count - 1; i >= 0; i--)
            {
                if (ActiveSystems[i] == null || ActiveSystems[i].Unit == null)
                {
                    ActiveSystems.RemoveAt(i);
                }
            }
        }

        public static bool LiveRoundDoUpdatePrefix(LiveRound __instance, float dt)
        {
            if (__instance != null && T14IrTopAttackGuidance.HasActiveMissiles)
            {
                T14IrTopAttackGuidance.Tick(__instance, dt);
            }
            if (ActiveSystems.Count == 0 || __instance == null) return true;
            if (__instance.IsSpall || __instance.IsDestroyed) return true;
            if (HandledRoundIds.Contains(__instance.ID)) return false;

            AmmoType info = __instance.Info;
            if (info == null && __instance.ShotInfo != null) info = __instance.ShotInfo.TypeInfo;
            if (info == null) return true;

            float caliber = info.Caliber;
            float speed = __instance.CurrentSpeed;
            // Cover ALL tank shells/ATGMs (>=55mm) AND sub-caliber APFSDS kinetic darts (>=18mm @ >=950 m/s) up to AfghanitMaxSpeed (2500 m/s)!
            bool validThreat = (caliber >= 55f) || (speed >= 950f && caliber >= 18f);
            if (!validThreat) return true;
            if (speed < 50f || speed > T14Config.AfghanitMaxSpeed.Value) return true;

            Vector3 rPos = __instance.transform.position;
            Vector3 rFwd = __instance.transform.forward;
            // Swept forward lookahead segment prevents 1500-2100 m/s APFSDS rounds from tunneling past APS between frames!
            float lookAhead = Mathf.Clamp(speed * Mathf.Max(dt, Time.fixedDeltaTime, 0.016f) * 1.25f + 18f, 18f, 95f);
            float minCosArc = Mathf.Cos(T14Config.AfghanitArcHalfAngle.Value * Mathf.Deg2Rad);

            for (int i = ActiveSystems.Count - 1; i >= 0; i--)
            {
                T14AfghanitAps sys = ActiveSystems[i];
                if (sys == null || sys.Unit == null)
                {
                    ActiveSystems.RemoveAt(i);
                    continue;
                }
                if (sys.Charges <= 0) continue;
                if (sys.Unit.Destroyed || sys.Unit.UnitIncapacitated) continue;
                if (__instance.Shooter == sys.Unit) continue;

                Transform centerRef = sys.TurretRef != null ? sys.TurretRef : sys.transform;
                Vector3 tankCenter = centerRef.position + Vector3.up * 0.4f;
                Vector3 toTank = tankCenter - rPos;
                float dist = toTank.magnitude;

                if (dist < 2.5f || dist > lookAhead) continue;

                Vector3 toTankDir = toTank / dist;
                float headingDot = Vector3.Dot(rFwd, toTankDir);
                if (headingDot < 0.80f) continue;

                // Distance from tank center to projectile's swept path segment [rPos, rPos + rFwd * lookAhead]
                // Tight 2.8m radius guarantees real incoming hits are stopped while near-misses don't waste APS charges!
                float proj = Mathf.Clamp(dist * headingDot, 0f, lookAhead);
                Vector3 closestPt = rPos + rFwd * proj;
                if ((closestPt - tankCenter).sqrMagnitude > 7.84f) continue;

                Vector3 flatIncoming = -toTankDir;
                flatIncoming.y = 0f;
                Vector3 flatTurretFwd = centerRef.forward;
                flatTurretFwd.y = 0f;
                if (flatIncoming.sqrMagnitude > 0.001f && flatTurretFwd.sqrMagnitude > 0.001f)
                {
                    float arcCos = Vector3.Dot(flatIncoming.normalized, flatTurretFwd.normalized);
                    if (arcCos < minCosArc) continue;
                }

                // Place detonation effect visually right along the intercept envelope (~10-12m ahead of turret, not 70m away!)
                Vector3 burstPos = (dist > 14f) ? (rPos + rFwd * Mathf.Min(dist - 12f, proj)) : rPos;
                sys.InterceptRound(__instance, info, burstPos, dist, speed);
                return false; // Skip LiveRound.DoUpdate raycast so kinetic dart CANNOT hit/damage armor!
            }
            return true;
        }

        private void InterceptRound(LiveRound round, AmmoType info, Vector3 pos, float dist, float speed)
        {
            if (Charges <= 0 || _interceptCount >= MaxCharges) return;
            if (HandledRoundIds.Count > 2048) HandledRoundIds.Clear();
            if (!HandledRoundIds.Add(round.ID)) return;

            _interceptCount++;
            Charges = Mathf.Max(0, MaxCharges - _interceptCount);
            _lastInterceptTime = Time.time;
            _lastInterceptLabel = (info != null && !string.IsNullOrEmpty(info.Name)) ? info.Name : (info.Caliber.ToString("F0") + "mm");

            MelonLogger.Msg(string.Format("[T14Armata][Afghanit] Intercept #{0}/{1}: {2} ({3:F0}mm, {4:F0} m/s) at {5:F1}m! Remaining charges: {6}/{7}",
                _interceptCount, MaxCharges, _lastInterceptLabel, info.Caliber, speed, dist, Charges, MaxCharges));

            try { round.transform.position = pos; } catch { }

            try
            {
                if (LiveRoundAddEvent != null)
                {
                    LiveRoundAddEvent.Invoke(round, new object[] { "Intercepted by T-14 Afghanit APS" });
                }
            }
            catch { }

            try
            {
                if (ParticleEffectsManager.Instance != null && info != null)
                {
                    ParticleEffectsManager.Instance.CreateImpactEffectOfType(
                        info, ParticleEffectsManager.FusedStatus.Fuzed, ParticleEffectsManager.SurfaceMaterial.Steel, false, pos, null);
                }
            }
            catch { }

            try
            {
                if (LiveRoundDoBlast != null) LiveRoundDoBlast.Invoke(round, null);
            }
            catch { }

            try { round.Detonate(); } catch { }
            try { round.ForceDestroy(); } catch { }
        }

        private static void DrawSolidRect(float x, float y, float w, float h, Color c)
        {
            Texture2D px = T14MeshAssets.GetWhitePixel();
            GUI.color = c;
            GUI.DrawTexture(new Rect(x, y, w, h), px);
        }

        private static void DrawOutlinedRect(float x, float y, float w, float h, Color fill, Color outline)
        {
            DrawSolidRect(x - 1f, y - 1f, w + 2f, h + 2f, outline);
            DrawSolidRect(x, y, w, h, fill);
        }

        private static void DrawRotatedLine(Vector2 a, Vector2 b, float thickness, Color c)
        {
            Vector2 d = b - a;
            float len = d.magnitude;
            if (len < 0.5f) return;
            float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            Matrix4x4 oldM = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, a);
            DrawSolidRect(a.x, a.y - thickness * 0.5f, len, thickness, c);
            GUI.matrix = oldM;
        }

        private void DrawBlackChip(Rect r, string text, Color textColor)
        {
            DrawSolidRect(r.x, r.y, r.width, r.height, new Color(0f, 0f, 0f, 0.98f));
            _tvdChipStyle.normal.textColor = textColor;
            GUI.color = Color.white;
            GUI.Label(r, text, _tvdChipStyle);
        }

        private void DrawOutlinedLabel(Rect r, string text, GUIStyle style, Color fg, Color outline)
        {
            style.normal.textColor = outline;
            GUI.Label(new Rect(r.x - 1f, r.y, r.width, r.height), text, style);
            GUI.Label(new Rect(r.x + 1f, r.y, r.width, r.height), text, style);
            GUI.Label(new Rect(r.x, r.y - 1f, r.width, r.height), text, style);
            GUI.Label(new Rect(r.x, r.y + 1f, r.width, r.height), text, style);
            style.normal.textColor = fg;
            GUI.Label(r, text, style);
        }

        private string GetAmmoShortRussianCode(bool isCommanderRws, out bool ready)
        {
            ready = true;
            if (isCommanderRws) return "КД-";
            if (Controller != null && Controller.MainWeapon != null)
            {
                ready = Controller.MainWeapon.AbleToFire;
                AmmoType cur = Controller.MainWeapon.CurrentAmmoType;
                if (cur != null && !string.IsNullOrEmpty(cur.Name))
                {
                    string n = cur.Name.ToUpperInvariant();
                    if (n.IndexOf("ATGM") >= 0 || n.IndexOf("3UBK") >= 0 || n.IndexOf("9M119") >= 0) return "ТУР";
                    if (n.IndexOf("HEAT") >= 0 || n.IndexOf("3BK") >= 0) return "КС-";
                    if (n.IndexOf("HE") >= 0 || n.IndexOf("3OF") >= 0 || n.IndexOf("TELNIK") >= 0) return "ОФ-";
                }
            }
            return "ВИ-";
        }

        private float GetActiveRangeMeters(bool isCommanderRws)
        {
            if (Controller == null) return 0f;
            if (isCommanderRws)
            {
                return (Controller.RwsFcs != null && Controller.RwsFcs.CurrentRange > 1f)
                    ? Controller.RwsFcs.CurrentRange
                    : Controller.RwsLastLasedRange;
            }
            return (Controller.MainFcs != null) ? Controller.MainFcs.CurrentRange : 0f;
        }

        private void DrawTacticalTargetAndHkOverlays(float cx, float topY, float s, Color ol)
        {
            // Target Size-Adaptive Outline Box & Active Auto-Tracker ('X') + Ballistic Lead Pip!
            if (Controller != null && Controller.HasTargetOutlineRect)
            {
                bool locked = (Controller.TrackedTarget != null);
                Unit tgt = locked ? Controller.TrackedTarget : Controller.HoveredTarget;
                Rect tr = Controller.TargetOutlineRect;
                Color boxCol = locked ? new Color(0.22f, 1.0f, 0.48f, 0.96f) : new Color(0.96f, 0.97f, 0.98f, 0.90f);
                float cArm = Mathf.Clamp(Mathf.Min(tr.width, tr.height) * 0.28f, 8f * s, 26f * s);
                float bt = locked ? Mathf.Max(2f, Mathf.Round(2.2f * s)) : Mathf.Max(1.5f, Mathf.Round(1.8f * s));

                if (locked)
                {
                    Color thin = new Color(boxCol.r, boxCol.g, boxCol.b, 0.45f);
                    DrawSolidRect(tr.x, tr.y, tr.width, 1f, thin);
                    DrawSolidRect(tr.x, tr.yMax - 1f, tr.width, 1f, thin);
                    DrawSolidRect(tr.x, tr.y, 1f, tr.height, thin);
                    DrawSolidRect(tr.xMax - 1f, tr.y, 1f, tr.height, thin);
                }

                DrawOutlinedRect(tr.x, tr.y, cArm, bt, boxCol, ol);
                DrawOutlinedRect(tr.x, tr.y, bt, cArm, boxCol, ol);
                DrawOutlinedRect(tr.xMax - cArm, tr.y, cArm, bt, boxCol, ol);
                DrawOutlinedRect(tr.xMax - bt, tr.y, bt, cArm, boxCol, ol);
                DrawOutlinedRect(tr.x, tr.yMax - bt, cArm, bt, boxCol, ol);
                DrawOutlinedRect(tr.x, tr.yMax - cArm, bt, cArm, boxCol, ol);
                DrawOutlinedRect(tr.xMax - cArm, tr.yMax - bt, cArm, bt, boxCol, ol);
                DrawOutlinedRect(tr.xMax - bt, tr.yMax - cArm, bt, cArm, boxCol, ol);

                string tName = (tgt != null && !string.IsNullOrEmpty(tgt.FriendlyName)) ? tgt.FriendlyName : "TARGET";
                string tag = locked
                    ? string.Format("[TRK] {0}  {1:F0}m  {2:F0} km/h", tName, Controller.TargetDistanceM, Controller.TargetSpeedKmh)
                    : string.Format("{0}  {1:F0}m  [X:LOCK]", tName, Controller.TargetDistanceM);
                DrawOutlinedLabel(new Rect(tr.center.x - 160f, tr.y - 24f, 320f, 22f), tag, _tvdMonoStyle, boxCol, ol);

                if (locked && Controller.HasLeadScreenPos && Controller.TargetSpeedKmh > 2.5f)
                {
                    Vector2 lp = Controller.LeadScreenPos;
                    float r = 6f * s;
                    Color leadCol = new Color(1.0f, 0.85f, 0.20f, 0.96f);
                    DrawOutlinedRect(lp.x - r, lp.y - 1f, r * 2f, 2f, leadCol, ol);
                    DrawOutlinedRect(lp.x - 1f, lp.y - r, 2f, r * 2f, leadCol, ol);
                }
            }

            // Hunter-Killer Status Strip (Commander RWS -> Main 125mm Turret Auto-Slew!)
            if (Controller != null && Controller.HunterKillerActive)
            {
                Color hkCol = Controller.HunterKillerAligned
                    ? new Color(0.25f, 1.0f, 0.45f, 0.96f)
                    : new Color(1.0f, 0.82f, 0.22f, 0.96f);
                string hkText = Controller.HunterKillerAligned
                    ? string.Format("HUNTER-KILLER ALIGNED ({0:F0}m)  —  [SHIFT+T / V: FIRE MAIN GUN]", Controller.HunterKillerRangeM)
                    : string.Format("HUNTER-KILLER SLEWING -> {0:F0}m   Δ {1:F0}°", Controller.HunterKillerRangeM, Controller.HunterKillerAngleErr);
                DrawOutlinedLabel(new Rect(cx - 320f, topY, 640f, 24f), hkText, _tvdMonoStyle, hkCol, ol);
            }
        }

        // Authentic Russian Irbis-K / Sosna-U 4:3 B&W Thermal TVD (solid black sidebars, black status chips, dashed center cross, thin corner gates!)
        private void DrawRealisticTvdReticle(CameraSlot activeSlot, bool isCommanderRws, bool blackHot)
        {
            float sw = Screen.width;
            float sh = Screen.height;
            float cx = sw * 0.5f;
            float cy = sh * 0.5f;
            float s = Mathf.Clamp(sh / 1080f, 0.70f, 1.50f);

            // 1. Authentic 4:3 / 1.28:1 black monitor pillar-box bars on left & right
            float viewW = Mathf.Min(sw, Mathf.Round(sh * 1.28f));
            float sideW = Mathf.Max(0f, (sw - viewW) * 0.5f);
            if (sideW > 1f)
            {
                DrawSolidRect(0f, 0f, sideW, sh, Color.black);
                DrawSolidRect(sw - sideW, 0f, sideW, sh, Color.black);
            }

            // 2. Polarity-matched razor-sharp reticle ink (dark charcoal on bright WHOT, bright white on dark BHOT)
            Color ink = blackHot ? new Color(0.95f, 0.96f, 0.97f, 0.96f) : new Color(0.05f, 0.05f, 0.06f, 0.96f);
            Color halo = blackHot ? new Color(0.02f, 0.02f, 0.02f, 0.45f) : new Color(0.96f, 0.96f, 0.96f, 0.32f);
            float t = Mathf.Max(2f, Mathf.Round(2.0f * s));
            float ob = 1f;

            // 3. Central Dashed Crosshair (exact proportions of real Sosna-U / Irbis-K TVD!)
            float inH = 27f * s;
            float inV = 26f * s;
            float gap = 11f * s;
            float outH = 29f * s;
            float outV = 25f * s;

            // Subtle halo pass
            DrawSolidRect(cx - inH - ob, cy - t * 0.5f - ob, inH * 2f + ob * 2f, t + ob * 2f, halo);
            DrawSolidRect(cx - t * 0.5f - ob, cy - inV - ob, t + ob * 2f, inV * 2f + ob * 2f, halo);
            DrawSolidRect(cx - inH - gap - outH - ob, cy - t * 0.5f - ob, outH + ob * 2f, t + ob * 2f, halo);
            DrawSolidRect(cx + inH + gap - ob, cy - t * 0.5f - ob, outH + ob * 2f, t + ob * 2f, halo);
            DrawSolidRect(cx - t * 0.5f - ob, cy - inV - gap - outV - ob, t + ob * 2f, outV + ob * 2f, halo);
            DrawSolidRect(cx - t * 0.5f - ob, cy + inV + gap - ob, t + ob * 2f, outV + ob * 2f, halo);

            // Crisp dashed ink pass
            DrawSolidRect(cx - inH, cy - t * 0.5f, inH * 2f, t, ink);
            DrawSolidRect(cx - t * 0.5f, cy - inV, t, inV * 2f, ink);
            DrawSolidRect(cx - inH - gap - outH, cy - t * 0.5f, outH, t, ink);
            DrawSolidRect(cx + inH + gap, cy - t * 0.5f, outH, t, ink);
            DrawSolidRect(cx - t * 0.5f, cy - inV - gap - outV, t, outV, ink);
            DrawSolidRect(cx - t * 0.5f, cy + inV + gap, t, outV, ink);

            // 4. Four Thin Outer L-Brackets (TVD Gate Frame)
            float gx = 240f * s;
            float gy = 250f * s;
            float gl = 72f * s;
            // Top-Left
            DrawOutlinedRect(cx - gx, cy - gy, gl, t, ink, halo);
            DrawOutlinedRect(cx - gx, cy - gy, t, gl, ink, halo);
            // Top-Right
            DrawOutlinedRect(cx + gx - gl, cy - gy, gl, t, ink, halo);
            DrawOutlinedRect(cx + gx - t, cy - gy, t, gl, ink, halo);
            // Bottom-Left
            DrawOutlinedRect(cx - gx, cy + gy - t, gl, t, ink, halo);
            DrawOutlinedRect(cx - gx, cy + gy - gl, t, gl, ink, halo);
            // Bottom-Right
            DrawOutlinedRect(cx + gx - gl, cy + gy - t, gl, t, ink, halo);
            DrawOutlinedRect(cx + gx - t, cy + gy - gl, t, gl, ink, halo);

            // 5. Top 3 Solid-Black Status Chips: [ВИ-] [++0305] [06]
            _tvdChipStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(22f * s), 14, 34);
            _tvdHintStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(12f * s), 9, 18);
            bool gunReady;
            string ammoCode = GetAmmoShortRussianCode(isCommanderRws, out gunReady);
            float rangeM = GetActiveRangeMeters(isCommanderRws);
            string rangeChip = (rangeM > 1f) ? string.Format("++{0:0000}", Mathf.RoundToInt(Mathf.Clamp(rangeM, 0f, 9999f))) : "++----";
            float fov = Mathf.Max(0.4f, activeSlot.CurrentFov);
            int magInt = Mathf.Clamp(Mathf.RoundToInt(60f / fov), 1, 99);
            string magChip = string.Format("{0:00}", magInt);

            float topY = 28f * s;
            float chH = 38f * s;
            float w1 = 76f * s, w2 = 132f * s, w3 = 64f * s, cg = 14f * s;
            float totTop = w1 + cg + w2 + cg + w3;
            float tx = cx - totTop * 0.5f;
            DrawBlackChip(new Rect(tx, topY, w1, chH), ammoCode, Color.white);
            DrawBlackChip(new Rect(tx + w1 + cg, topY, w2, chH), rangeChip, Color.white);
            DrawBlackChip(new Rect(tx + w1 + cg + w2 + cg, topY, w3, chH), magChip, Color.white);

            // 6. Bottom 4 Solid-Black Status Chips: [ССЗ ОК] [ЛД ОК] [БВ ОК] [СТВ ОК]
            bool locked = (Controller != null && Controller.TrackedTarget != null);
            string c1 = locked ? "АВТ ТРК" : "ССЗ ОК";
            Color c1Col = locked ? new Color(0.35f, 1.0f, 0.55f, 1f) : Color.white;
            string c2 = (rangeM > 1f) ? "ЛД ОК" : "ЛД --";
            Color c2Col = (rangeM > 1f) ? Color.white : new Color(0.85f, 0.85f, 0.85f, 1f);
            string c3 = isCommanderRws
                ? string.Format("РВС {0}", Controller != null ? Controller.RwsAmmoRemaining : 0)
                : (gunReady ? "БВ ОК" : "ЗАГР");
            Color c3Col = (!isCommanderRws && !gunReady) ? new Color(1.0f, 0.80f, 0.25f, 1f) : Color.white;
            string c4 = "СТВ ОК";

            float botY = sh - 68f * s;
            float bw = 132f * s;
            float bGap = Mathf.Clamp((viewW - bw * 4f - 220f * s) / 3f, 14f * s, 90f * s);
            float totBot = bw * 4f + bGap * 3f;
            float bx = cx - totBot * 0.5f;
            DrawBlackChip(new Rect(bx, botY, bw, chH), c1, c1Col);
            DrawBlackChip(new Rect(bx + (bw + bGap), botY, bw, chH), c2, c2Col);
            DrawBlackChip(new Rect(bx + (bw + bGap) * 2f, botY, bw, chH), c3, c3Col);
            DrawBlackChip(new Rect(bx + (bw + bGap) * 3f, botY, bw, chH), c4, Color.white);

            // Minimal muted control hint at very bottom edge
            string hint = blackHot
                ? "BHOT [LCtrl+T]   DAY [N]   LRF [E]   X:TRK   V:RWS"
                : "WHOT [LCtrl+T]   DAY [N]   LRF [E]   X:TRK   V:RWS";
            if (isCommanderRws) hint = hint.Replace("V:RWS", "V:MAIN   H:HK");
            _tvdHintStyle.normal.textColor = new Color(0.82f, 0.84f, 0.86f, 0.78f);
            GUI.color = Color.white;
            GUI.Label(new Rect(sideW, sh - 26f * s, viewW, 22f * s), hint, _tvdHintStyle);

            // 7. Live auto-tracker box, lead cross & Hunter-Killer banner
            DrawTacticalTargetAndHkOverlays(cx, topY + chH + 10f * s, s, new Color(0.02f, 0.02f, 0.03f, 0.94f));
        }

        // Authentic Russian Sosna-U / Irbis-K Daylight Sight (precision inverted '^' chevron, split hairlines, zoom-out single ticks vs zoom-in double '|| / =' stadia!)
        private void DrawRealisticDayReticle(CameraSlot activeSlot, bool isCommanderRws)
        {
            float sw = Screen.width;
            float sh = Screen.height;
            float cx = sw * 0.5f;
            float cy = sh * 0.5f;
            float s = Mathf.Clamp(sh / 1080f, 0.70f, 1.50f);
            float fov = Mathf.Max(0.4f, activeSlot.CurrentFov);
            bool zoomIn = (fov < 7.0f);

            // 1. Subtle circular optic tube corner vignette in zoom-out (exact Sosna-U wide-angle feel!)
            if (!zoomIn && !isCommanderRws)
            {
                Texture2D vig = T14MeshAssets.GetOpticVignetteTexture();
                if (vig != null)
                {
                    GUI.color = new Color(1f, 1f, 1f, 0.92f);
                    GUI.DrawTexture(new Rect(0f, 0f, sw, sh), vig, ScaleMode.StretchToFill, true);
                }
            }

            Color ink = new Color(0.05f, 0.05f, 0.05f, 0.96f);
            Color halo = new Color(0.95f, 0.96f, 0.97f, 0.30f);
            float t = Mathf.Max(1.6f, 1.9f * s);
            float ob = 1f;

            // 2. Razor-sharp Center Inverted Chevron '^' (peak right at exact center cx, cy!)
            float chevW = (zoomIn ? 8.5f : 6.5f) * s;
            float chevH = (zoomIn ? 12.5f : 9.5f) * s;
            Vector2 pApex = new Vector2(cx, cy);
            Vector2 pL = new Vector2(cx - chevW, cy + chevH);
            Vector2 pR = new Vector2(cx + chevW, cy + chevH);
            DrawRotatedLine(pL, pApex, t + ob * 1.4f, halo);
            DrawRotatedLine(pR, pApex, t + ob * 1.4f, halo);
            DrawRotatedLine(pL, pApex, t, ink);
            DrawRotatedLine(pR, pApex, t, ink);

            // 3. Split Horizontal Bars & Lower Vertical Stem (ZERO upper stem cluttering the chevron!)
            float hGap = (zoomIn ? 14f : 11f) * s;
            float hLen = (zoomIn ? 46f : 26f) * s;
            float vGap = (zoomIn ? 16f : 12f) * s;
            float vLen = (zoomIn ? 58f : 26f) * s;

            // Subtle halo pass
            DrawSolidRect(cx - hGap - hLen - ob, cy - t * 0.5f - ob, hLen + ob * 2f, t + ob * 2f, halo);
            DrawSolidRect(cx + hGap - ob, cy - t * 0.5f - ob, hLen + ob * 2f, t + ob * 2f, halo);
            DrawSolidRect(cx - t * 0.5f - ob, cy + vGap - ob, t + ob * 2f, vLen + ob * 2f, halo);

            // Crisp ink pass
            DrawSolidRect(cx - hGap - hLen, cy - t * 0.5f, hLen, t, ink);
            DrawSolidRect(cx + hGap, cy - t * 0.5f, hLen, t, ink);
            DrawSolidRect(cx - t * 0.5f, cy + vGap, t, vLen, ink);

            // 4. Zoom-Responsive Outer Stadia Reference Marks (zoom-out single ticks vs zoom-in double '||' & '=' bars!)
            if (!zoomIn)
            {
                // Single short inner vertical ticks left/right
                float inX = 108f * s, inH = 14f * s;
                DrawOutlinedRect(cx - inX, cy - inH * 0.5f, t, inH, ink, halo);
                DrawOutlinedRect(cx + inX - t, cy - inH * 0.5f, t, inH, ink, halo);

                // Single taller outer vertical ticks left/right
                float outX = 215f * s, outH = 44f * s;
                DrawOutlinedRect(cx - outX, cy - outH * 0.5f, t, outH, ink, halo);
                DrawOutlinedRect(cx + outX - t, cy - outH * 0.5f, t, outH, ink, halo);

                // Single horizontal ticks above (inner + outer)
                DrawOutlinedRect(cx - 8f * s, cy - 115f * s, 16f * s, t, ink, halo);
                DrawOutlinedRect(cx - 22f * s, cy - 230f * s, 44f * s, t, ink, halo);

                // Single vertical inner tick + horizontal outer tick below
                DrawOutlinedRect(cx - t * 0.5f, cy + 102f * s, t, 30f * s, ink, halo);
                DrawOutlinedRect(cx - 22f * s, cy + 215f * s, 44f * s, t, ink, halo);
            }
            else
            {
                // Authentic ZOOM-IN Double Parallel Vertical Stadia Bars ('||') left & right!
                float dblX = 248f * s, dblSep = 5f * s, dblH = 44f * s;
                DrawOutlinedRect(cx - dblX - dblSep, cy - dblH * 0.5f, t, dblH, ink, halo);
                DrawOutlinedRect(cx - dblX, cy - dblH * 0.5f, t, dblH, ink, halo);
                DrawOutlinedRect(cx + dblX, cy - dblH * 0.5f, t, dblH, ink, halo);
                DrawOutlinedRect(cx + dblX + dblSep, cy - dblH * 0.5f, t, dblH, ink, halo);

                // Authentic ZOOM-IN Double Parallel Horizontal Stadia Bars ('=') above!
                float dblY = 275f * s, dblW = 40f * s;
                DrawOutlinedRect(cx - dblW * 0.5f, cy - dblY - dblSep, dblW, t, ink, halo);
                DrawOutlinedRect(cx - dblW * 0.5f, cy - dblY, dblW, t, ink, halo);

                // Outer edge tall vertical ticks & lower vertical bar
                float edgeX = Mathf.Min(sw * 0.485f, 520f * s);
                DrawOutlinedRect(cx - edgeX, cy - 42f * s, t, 84f * s, ink, halo);
                DrawOutlinedRect(cx + edgeX - t, cy - 42f * s, t, 84f * s, ink, halo);
                DrawOutlinedRect(cx - t * 0.5f, cy + 295f * s, t, 68f * s, ink, halo);
            }

            // 5. Clean, unobtrusive minimal bottom telemetry line (matches real glass-optic feel without clutter!)
            bool gunReady;
            float rangeM = GetActiveRangeMeters(isCommanderRws);
            string ammoName = isCommanderRws
                ? string.Format("12.7mm KORD {0}/{1}", Controller != null ? Controller.RwsAmmoRemaining : 0, Controller != null ? Controller.RwsAmmoMax : 300)
                : ((Controller != null && Controller.MainWeapon != null && Controller.MainWeapon.CurrentAmmoType != null)
                    ? Controller.MainWeapon.CurrentAmmoType.Name : "2A82-1M");
            GetAmmoShortRussianCode(isCommanderRws, out gunReady);
            string readyTag = isCommanderRws ? "" : (gunReady ? "  [READY]" : "  [LOADING]");
            string rangeStr = (rangeM > 1f) ? string.Format("{0:0000} m", Mathf.RoundToInt(rangeM)) : "---- m";
            float mag = 60f / fov;
            string dayInfo = string.Format("{0}   |   {1:F1}x   |   {2}{3}   |   TVD [N]   {4}",
                rangeStr, mag, ammoName, readyTag, isCommanderRws ? "V:MAIN" : "V:RWS");
            Color dayFg = new Color(0.96f, 0.97f, 0.98f, 0.92f);
            Color dayOl = new Color(0.02f, 0.02f, 0.03f, 0.92f);
            DrawOutlinedLabel(new Rect(cx - 340f, sh - 38f * s, 680f, 26f * s), dayInfo, _tvdHintStyle, dayFg, dayOl);

            // 6. Keep live auto-tracker box, lead cross & Hunter-Killer strip usable in Day mode too!
            DrawTacticalTargetAndHkOverlays(cx, 26f * s, s, dayOl);
        }

        private void OnGUI()
        {
            if (Unit == null) return;
            if (PlayerInput.Instance == null || PlayerInput.Instance.CurrentPlayerUnit != Unit) return;
            if (AarController.InAar) return;

            if (_hudBoxStyle == null)
            {
                _hudBoxStyle = new GUIStyle(GUI.skin.box);
                _hudTextStyle = new GUIStyle(GUI.skin.label);
                _hudTextStyle.fontSize = 14;
                _hudTextStyle.fontStyle = FontStyle.Bold;
                _hudTextStyle.alignment = TextAnchor.MiddleCenter;

                _tvdMonoStyle = new GUIStyle(GUI.skin.label);
                _tvdMonoStyle.fontSize = 14;
                _tvdMonoStyle.fontStyle = FontStyle.Bold;
                _tvdMonoStyle.alignment = TextAnchor.MiddleCenter;

                _tvdBigRangeStyle = new GUIStyle(GUI.skin.label);
                _tvdBigRangeStyle.fontSize = 22;
                _tvdBigRangeStyle.fontStyle = FontStyle.Bold;
                _tvdBigRangeStyle.alignment = TextAnchor.MiddleCenter;

                _tvdChipStyle = new GUIStyle(GUI.skin.label);
                _tvdChipStyle.fontSize = 22;
                _tvdChipStyle.fontStyle = FontStyle.Bold;
                _tvdChipStyle.alignment = TextAnchor.MiddleCenter;

                _tvdHintStyle = new GUIStyle(GUI.skin.label);
                _tvdHintStyle.fontSize = 12;
                _tvdHintStyle.fontStyle = FontStyle.Bold;
                _tvdHintStyle.alignment = TextAnchor.MiddleCenter;
            }

            Color oldColor = GUI.color;
            CameraSlot activeSlot = CameraSlot.ActiveInstance;

            // 1. Authentic Russian Sosna-U / Irbis-K Reticles for BOTH TVD (4:3 B&W monitor) AND Daylight Sight (chevron '^' + zoom stadia)!
            if (T14Config.ShowTvdCrosshairGui.Value && activeSlot != null && !activeSlot.IsExterior)
            {
                bool isThermal = (activeSlot.VisionType == NightVisionType.Thermal);
                bool isCommanderRws = (Controller != null && Controller.CommanderRwsSlot != null &&
                    (activeSlot == Controller.CommanderRwsSlot || activeSlot == Controller.CommanderRwsSlot.LinkedNightSight));

                if (isThermal)
                {
                    bool blackHot = false;
                    try
                    {
                        if (CameraSlotPolarityField != null) blackHot = (bool)CameraSlotPolarityField.GetValue(activeSlot);
                    }
                    catch { }
                    DrawRealisticTvdReticle(activeSlot, isCommanderRws, blackHot);
                }
                else
                {
                    DrawRealisticDayReticle(activeSlot, isCommanderRws);
                }
            }

            // 1B. Compact 3rd-person RWS aim indicator when player switches to 12.7mm Kord RWS via 'V'
            if (Controller != null && Controller.IsRws3pActive && activeSlot != null && activeSlot.IsExterior)
            {
                float pw = 320f, ph = 28f;
                Rect pr = new Rect((Screen.width - pw) * 0.5f, Screen.height - 96f, pw, ph);
                GUI.color = new Color(0.10f, 0.25f, 0.14f, 0.85f);
                GUI.Box(pr, GUIContent.none, _hudBoxStyle);
                GUI.color = new Color(0.45f, 1.0f, 0.62f, 1f);
                GUI.Label(pr, string.Format("RWS 12.7mm KORD [3P AIM]  {0}/{1}  |  V: MAIN", Controller.RwsAmmoRemaining, Controller.RwsAmmoMax), _hudTextStyle);
            }

            // 1C. Highlight enemy vehicles & infantry actively aiming at your T-14 (on-screen boxes + off-screen directional chevrons!)
            if (T14Config.ShowThreatHighlight.Value && Controller != null && Controller.ActiveThreats.Count > 0)
            {
                bool isThermalNow = (activeSlot != null && !activeSlot.IsExterior && activeSlot.VisionType == NightVisionType.Thermal);
                DrawAimingThreatHighlights(isThermalNow);
            }

            // 1D. Javelin-style IR Top-Attack ATGM lock box & mode badge (Day + Thermal gunner sights!)
            if (T14Config.TopAttackAtgmEnabled.Value && Controller != null && Controller.IsAtgmSelected && activeSlot != null && !activeSlot.IsExterior)
            {
                DrawTopAttackAtgmOverlay();
            }

            // 2. Afghanit APS Charge Badge
            if (T14Config.ShowApsHud.Value && MaxCharges > 0)
            {
                bool recentIntercept = (Time.time - _lastInterceptTime) < 2.5f;
                float w = recentIntercept ? 270f : 195f;
                float h = 30f;
                Rect rect = new Rect(Screen.width - w - 18f, Screen.height - 96f, w, h);

                if (recentIntercept)
                {
                    GUI.color = new Color(1f, 0.72f, 0.15f, 0.92f);
                    _hudTextStyle.normal.textColor = new Color(1f, 0.9f, 0.35f, 1f);
                }
                else if (Charges > 0)
                {
                    GUI.color = new Color(0.1f, 0.25f, 0.14f, 0.78f);
                    _hudTextStyle.normal.textColor = new Color(0.55f, 1f, 0.62f, 1f);
                }
                else
                {
                    GUI.color = new Color(0.32f, 0.1f, 0.1f, 0.82f);
                    _hudTextStyle.normal.textColor = new Color(1f, 0.45f, 0.45f, 1f);
                }

                GUI.Box(rect, GUIContent.none, _hudBoxStyle);
                string text = recentIntercept
                    ? ("AFGHANIT INTERCEPT! (" + Charges + "/" + MaxCharges + ")")
                    : (Charges > 0 ? ("AFGHANIT APS: " + Charges + "/" + MaxCharges) : "AFGHANIT APS: DEPLETED");
                GUI.Label(rect, text, _hudTextStyle);
            }

            GUI.color = oldColor;
        }

        private void DrawAimingThreatHighlights(bool isThermalNow)
        {
            float sw = Screen.width;
            float sh = Screen.height;
            float s = Mathf.Clamp(sh / 1080f, 0.70f, 1.50f);
            float pulse = 0.72f + 0.28f * Mathf.Sin(Time.unscaledTime * 8.0f);
            Color ol = new Color(0.02f, 0.02f, 0.03f, 0.94f);

            int atgmCount = 0;
            int total = Controller.ActiveThreats.Count;
            for (int i = 0; i < total; i++)
            {
                T14ArmataController.ThreatEntry te = Controller.ActiveThreats[i];
                if (te.IsGuidingAtgm) atgmCount++;

                Color baseCol;
                string tagPrefix;
                if (te.IsGuidingAtgm)
                {
                    baseCol = new Color(1.0f, 0.16f, 0.16f, pulse);
                    tagPrefix = "ATGM!";
                }
                else if (te.IsInfantry)
                {
                    baseCol = new Color(1.0f, 0.78f, 0.15f, pulse);
                    tagPrefix = te.IsLocked ? "INF LOCK" : "INF AIM";
                }
                else
                {
                    baseCol = te.IsLocked
                        ? new Color(1.0f, 0.26f, 0.20f, pulse)
                        : new Color(1.0f, 0.56f, 0.16f, pulse);
                    tagPrefix = te.IsLocked ? "AIM LOCK" : "AIM";
                }

                if (te.IsOnScreen)
                {
                    Rect tr = te.ScreenRect;
                    float pad = te.IsInfantry ? 6f : 3f;
                    tr = new Rect(tr.x - pad, tr.y - pad, Mathf.Max(20f, tr.width + pad * 2f), Mathf.Max(20f, tr.height + pad * 2f));
                    float arm = Mathf.Clamp(Mathf.Min(tr.width, tr.height) * 0.30f, 7f * s, 22f * s);
                    float bt = Mathf.Max(2f, Mathf.Round(2.2f * s));

                    // Crisp 4-corner pulsing brackets
                    DrawOutlinedRect(tr.x, tr.y, arm, bt, baseCol, ol);
                    DrawOutlinedRect(tr.x, tr.y, bt, arm, baseCol, ol);
                    DrawOutlinedRect(tr.xMax - arm, tr.y, arm, bt, baseCol, ol);
                    DrawOutlinedRect(tr.xMax - bt, tr.y, bt, arm, baseCol, ol);
                    DrawOutlinedRect(tr.x, tr.yMax - bt, arm, bt, baseCol, ol);
                    DrawOutlinedRect(tr.x, tr.yMax - arm, bt, arm, baseCol, ol);
                    DrawOutlinedRect(tr.xMax - arm, tr.yMax - bt, arm, bt, baseCol, ol);
                    DrawOutlinedRect(tr.xMax - bt, tr.yMax - arm, bt, arm, baseCol, ol);

                    string lbl = string.Format("{0} {1:F0}m", tagPrefix, te.DistM);
                    DrawOutlinedLabel(new Rect(tr.center.x - 100f, tr.y - 22f * s, 200f, 20f * s), lbl, _tvdHintStyle, baseCol, ol);
                }
                else
                {
                    // Off-screen directional edge marker so flank/rear threats are immediately obvious
                    float rad = te.RelBearingDeg * Mathf.Deg2Rad;
                    float dirX = Mathf.Sin(rad);
                    float dirY = -Mathf.Cos(rad);
                    float halfW = sw * 0.5f - 64f * s;
                    float halfH = sh * 0.5f - 78f * s;
                    float scaleEdge = Mathf.Min(
                        Mathf.Abs(dirX) > 0.001f ? halfW / Mathf.Abs(dirX) : 9999f,
                        Mathf.Abs(dirY) > 0.001f ? halfH / Mathf.Abs(dirY) : 9999f);
                    float ex = sw * 0.5f + dirX * scaleEdge;
                    float ey = sh * 0.5f + dirY * scaleEdge;

                    string arrow = (Mathf.Abs(te.RelBearingDeg) > 135f) ? "▼" : (te.RelBearingDeg < 0f ? "◄" : "►");
                    string offLbl = string.Format("{0} {1} {2:F0}m", arrow, tagPrefix, te.DistM);
                    DrawOutlinedLabel(new Rect(ex - 70f, ey - 12f * s, 140f, 24f * s), offLbl, _tvdHintStyle, baseCol, ol);
                }
            }

            // Compact top-center threat summary pill (placed below TVD status chips in thermal mode!)
            float warnY = isThermalNow ? (76f * s) : (52f * s);
            string summary = (atgmCount > 0)
                ? string.Format("WARNING: {0} AIMING  ({1} ATGM!)", total, atgmCount)
                : string.Format("WARNING: {0} UNIT AIMING AT YOU", total);
            Color sumCol = (atgmCount > 0) ? new Color(1.0f, 0.20f, 0.20f, pulse) : new Color(1.0f, 0.65f, 0.16f, 0.96f);
            DrawOutlinedLabel(new Rect(sw * 0.5f - 220f, warnY, 440f, 22f * s), summary, _tvdMonoStyle, sumCol, ol);
        }

        private void DrawTopAttackAtgmOverlay()
        {
            float sw = Screen.width;
            float sh = Screen.height;
            float s = Mathf.Clamp(sh / 1080f, 0.70f, 1.50f);
            Color ol = new Color(0.02f, 0.02f, 0.03f, 0.94f);

            bool fnf = Controller.TopAttackModeEnabled;
            bool hasLock = fnf && Controller.TopAttackLockCandidate != null;

            if (hasLock && Controller.HasTopAttackLockRect)
            {
                Rect tr = Controller.TopAttackLockRect;
                float pad = 5f;
                tr = new Rect(tr.x - pad, tr.y - pad, Mathf.Max(26f, tr.width + pad * 2f), Mathf.Max(22f, tr.height + pad * 2f));
                Color lockCol = new Color(0.20f, 1.0f, 0.85f, 0.96f);
                float arm = Mathf.Clamp(Mathf.Min(tr.width, tr.height) * 0.34f, 8f * s, 26f * s);
                float bt = Mathf.Max(2f, Mathf.Round(2.0f * s));
                DrawOutlinedRect(tr.x, tr.y, arm, bt, lockCol, ol);
                DrawOutlinedRect(tr.x, tr.y, bt, arm, lockCol, ol);
                DrawOutlinedRect(tr.xMax - arm, tr.y, arm, bt, lockCol, ol);
                DrawOutlinedRect(tr.xMax - bt, tr.y, bt, arm, lockCol, ol);
                DrawOutlinedRect(tr.x, tr.yMax - bt, arm, bt, lockCol, ol);
                DrawOutlinedRect(tr.x, tr.yMax - arm, bt, arm, lockCol, ol);
                DrawOutlinedRect(tr.xMax - arm, tr.yMax - bt, arm, bt, lockCol, ol);
                DrawOutlinedRect(tr.xMax - bt, tr.yMax - arm, bt, arm, lockCol, ol);

                string tag = string.Format("[IR TOP-ATK LOCK] {0:F0}m", Controller.TopAttackLockDistM);
                DrawOutlinedLabel(new Rect(tr.center.x - 130f, tr.yMax + 4f * s, 260f, 20f * s), tag, _tvdHintStyle, lockCol, ol);
            }

            string badge;
            Color bCol;
            if (!fnf)
            {
                badge = "ATGM: DIRECT SACLOS  [J: IR TOP-ATK]";
                bCol = new Color(0.92f, 0.94f, 0.96f, 0.95f);
            }
            else if (hasLock)
            {
                badge = string.Format("ATGM: IR TOP-ATK LOCKED ({0:F0}m)  [J: SACLOS]", Controller.TopAttackLockDistM);
                bCol = new Color(0.20f, 1.0f, 0.85f, 0.98f);
            }
            else
            {
                badge = "ATGM: IR TOP-ATK (POINT/AUTO)  [J: SACLOS]";
                bCol = new Color(1.0f, 0.85f, 0.25f, 0.96f);
            }
            DrawOutlinedLabel(new Rect(sw * 0.5f - 230f, sh - 102f * s, 460f, 22f * s), badge, _tvdHintStyle, bCol, ol);
        }
    }

    internal static class T14IrTopAttackGuidance
    {
        private class TrackState
        {
            public LiveRound Round;
            public Unit Shooter;
            public Unit TargetUnit;
            public Vector3 FallbackPoint;
            public Vector3 LastTargetPos;
            public Vector3 SmoothedVel;
            public Vector3 LaunchPos;
            public float LaunchTime;
            public float CruiseAlt;
            public float LastDiveDist;
            public int Stage; // 0 = climb, 1 = cruise, 2 = terminal top-attack dive
            public bool HasLastPos;
        }

        private static readonly Dictionary<int, TrackState> Tracks = new Dictionary<int, TrackState>();
        private static readonly FieldInfo RoundRangedFuseActiveField = AccessTools.Field(typeof(LiveRound), "_rangedFuseActive");
        private static readonly FieldInfo RoundRangedFuseCountdownField = AccessTools.Field(typeof(LiveRound), "_rangedFuseCountdown");
        private static readonly FieldInfo RoundMaxTravelTimeField = AccessTools.Field(typeof(LiveRound), "_maxTravelTime");
        private static readonly FieldInfo RoundLayerMaskField = AccessTools.Field(typeof(LiveRound), "_layerMask");
        private static readonly FieldInfo RoundDetonatedField = AccessTools.Field(typeof(LiveRound), "_detonated");
        private static readonly FieldInfo RoundJetActiveField = AccessTools.Field(typeof(LiveRound), "_jetActive");
        public static bool HasActiveMissiles { get { return Tracks.Count > 0; } }

        public static void Register(LiveRound round, Unit shooter, Unit targetUnit, Vector3 fallbackPoint)
        {
            if (round == null) return;
            PruneStale();

            Vector3 lPos = round.transform.position;
            Vector3 tgtPos = (targetUnit != null && !targetUnit.Destroyed) ? GetRoofAimPoint(targetUnit) : fallbackPoint;
            float launchDist = Vector3.Distance(lPos, tgtPos);
            float cruiseHeight = Mathf.Clamp(launchDist * 0.055f, 18f, 58f);

            TrackState st = new TrackState();
            st.Round = round;
            st.Shooter = shooter;
            st.TargetUnit = targetUnit;
            st.FallbackPoint = fallbackPoint;
            st.LastTargetPos = tgtPos;
            st.HasLastPos = true;
            st.LaunchPos = lPos;
            st.LaunchTime = Time.time;
            st.CruiseAlt = tgtPos.y + cruiseHeight;
            st.LastDiveDist = 1e9f;
            st.Stage = (launchDist < 70f) ? 2 : 0;
            Tracks[round.ID] = st;

            if (round.Info != null)
            {
                if (round.Info.TurnSpeed < 16.0f) round.Info.TurnSpeed = 16.0f;
                round.Info.NoisePowerX = 0f;
                round.Info.NoisePowerY = 0f;
                round.Info.SpiralPower = 0f;
                round.Info.SpiralAngularRate = 0f;
                round.Info.ImpactFuseTime = 0f;
                round.Info.RangedFuseTime = 0f;
                round.Info.MaximumRange = Mathf.Max(round.Info.MaximumRange, 5000f);
            }
            if (RoundRangedFuseActiveField != null) RoundRangedFuseActiveField.SetValue(round, false);
            if (RoundRangedFuseCountdownField != null) RoundRangedFuseCountdownField.SetValue(round, 45f);
            if (RoundMaxTravelTimeField != null) RoundMaxTravelTimeField.SetValue(round, 45f);
            round.CurrentSpeed = Mathf.Min(round.CurrentSpeed, 150f);
            round.MaxSpeed = Mathf.Min(round.MaxSpeed, 150f);
            MelonLogger.Msg(string.Format(
                "[T14Armata][IR-ATGM] FnF launched! target='{0}' dist={1:F0}m cruise={2:F0}m stage={3} spd={4:F0}m/s",
                targetUnit != null ? targetUnit.FriendlyName : "POINT", launchDist, cruiseHeight, st.Stage, round.CurrentSpeed));
        }

        public static void Tick(LiveRound round, float dt)
        {
            TrackState st;
            if (!Tracks.TryGetValue(round.ID, out st)) return;
            if (round.IsDestroyed || round.IsSpall || Time.time - st.LaunchTime > 45f ||
                (RoundDetonatedField != null && (bool)RoundDetonatedField.GetValue(round)) ||
                (RoundJetActiveField != null && (bool)RoundJetActiveField.GetValue(round)))
            {
                Tracks.Remove(round.ID);
                return;
            }

            if (RoundRangedFuseActiveField != null) RoundRangedFuseActiveField.SetValue(round, false);
            if (RoundMaxTravelTimeField != null) RoundMaxTravelTimeField.SetValue(round, 45f);
            round.Guided = true;
            round.UseGravity = false;
            round.SkipGuidanceLockout = true;

            Vector3 rPos = round.transform.position;
            Vector3 tgtTop = st.FallbackPoint;
            float distNow = Vector3.Distance(rPos, tgtTop);
            if (st.TargetUnit != null && !st.TargetUnit.Destroyed && st.TargetUnit.gameObject.activeInHierarchy)
            {
                Vector3 curTop = GetRoofAimPoint(st.TargetUnit);
                if (st.HasLastPos && dt > 0.0005f)
                {
                    Vector3 iv = (curTop - st.LastTargetPos) / dt;
                    if (iv.magnitude < 45f)
                    {
                        st.SmoothedVel = Vector3.Lerp(st.SmoothedVel, iv, Mathf.Clamp01(dt * 4.5f));
                    }
                }
                st.LastTargetPos = curTop;
                st.HasLastPos = true;
                distNow = Vector3.Distance(rPos, curTop);
                if (distNow > 60f)
                {
                    float spd = Mathf.Max(100f, round.CurrentSpeed);
                    float tof = Mathf.Clamp((distNow - 60f) / spd, 0f, 3.0f);
                    tgtTop = curTop + st.SmoothedVel * tof;
                }
                else
                {
                    // Final 60m: pure direct roof-center lock (zero lead jitter!)
                    tgtTop = curTop;
                }
            }

            Vector3 toTgt = tgtTop - rPos;
            Vector3 horizVec = new Vector3(toTgt.x, 0f, toTgt.z);
            float horizDist = horizVec.magnitude;
            Vector3 horizDir = (horizDist > 0.5f) ? (horizVec / horizDist) : round.transform.forward;
            float altAboveTgt = rPos.y - tgtTop.y;
            float elapsed = Time.time - st.LaunchTime;

            // Keep missile clearing barrel cleanly for first 0.06s
            if (elapsed < 0.06f)
            {
                round.GoalVector = (horizDir + Vector3.up * 0.25f).normalized;
                return;
            }

            // Continuous C1-smooth aerospace top-attack profile (ZERO sharp V-kinks!):
            //   1. Smooth climb:  sin(q * pi/2)  -> levels off tangentially at 0 deg
            //   2. Level cruise:  holds cruiseAlt cleanly above trees/hills/berms
            //   3. Smooth plunge: cos(p * pi/2)  -> curves gracefully into ~29 deg top-attack roof hit!
            Vector3 totalHorizVec = new Vector3(tgtTop.x - st.LaunchPos.x, 0f, tgtTop.z - st.LaunchPos.z);
            float totalHorizDist = Mathf.Max(60f, totalHorizVec.magnitude);
            float apexH = Mathf.Max(14f, st.CruiseAlt - tgtTop.y);
            float climbSpan = Mathf.Min(totalHorizDist * 0.42f, Mathf.Clamp(apexH * 3.8f, 70f, 220f));
            float diveSpan = Mathf.Min(totalHorizDist * 0.48f, Mathf.Clamp(apexH * 2.85f, 65f, 175f));
            float horizFromLaunch = Mathf.Clamp(totalHorizDist - horizDist, 0f, totalHorizDist);

            if (st.Stage == 0 && horizFromLaunch >= climbSpan * 0.90f)
            {
                st.Stage = 1;
            }
            if (st.Stage < 2 && horizDist <= diveSpan)
            {
                st.Stage = 2;
                st.LastDiveDist = distNow;
                MelonLogger.Msg(string.Format("[T14Armata][IR-ATGM] Smooth dive start! horiz={0:F1}m alt={1:F1}m span={2:F0}m", horizDist, altAboveTgt, diveSpan));
            }

            // Carrot lookahead point slightly ahead along the smooth analytical curve
            float lookAhead = Mathf.Clamp(horizDist * 0.22f, 12f, 45f);
            float nextHorizDist = Mathf.Max(0f, horizDist - lookAhead);
            float nextFromLaunch = Mathf.Clamp(totalHorizDist - nextHorizDist, 0f, totalHorizDist);
            float desiredY;
            if (nextFromLaunch < climbSpan)
            {
                float q = Mathf.Clamp01(nextFromLaunch / Mathf.Max(1f, climbSpan));
                desiredY = Mathf.Lerp(st.LaunchPos.y, st.CruiseAlt, Mathf.Sin(q * Mathf.PI * 0.5f));
            }
            else if (nextHorizDist > diveSpan)
            {
                desiredY = st.CruiseAlt;
            }
            else
            {
                float p = Mathf.Clamp01(1f - (nextHorizDist / Mathf.Max(1f, diveSpan)));
                desiredY = tgtTop.y + apexH * Mathf.Cos(p * Mathf.PI * 0.5f);
            }

            Vector3 carrotXZ = rPos + horizDir * Mathf.Min(lookAhead, horizDist);
            Vector3 carrotPos = new Vector3(carrotXZ.x, desiredY, carrotXZ.z);
            Vector3 goalDir = (nextHorizDist <= 0.5f || distNow < 28f) ? toTgt.normalized : (carrotPos - rPos).normalized;

            round.GoalVector = goalDir;
            round.TurnSpeed = 16.0f;

            // Terminal outer-armor-surface handoff (NEVER teleport inside hull armor!).
            // Raycasts along strikeDir with LiveRound's own layer mask to find the outermost armor collider,
            // aligns the missile strictly OUTSIDE the skin, and lets DoUpdateImpl detonate HEAT externally
            // so the shaped-charge jet fires cleanly into the fighting compartment.
            if (st.Stage == 2 && toTgt.sqrMagnitude > 0.09f)
            {
                float stepLen = Mathf.Max(round.CurrentSpeed, 150f) * Mathf.Clamp(dt, 0.016f, 0.1f);
                Vector3 strikeDir = toTgt.normalized;

                if (st.TargetUnit != null && !st.TargetUnit.Destroyed && distNow <= Mathf.Max(16f, stepLen * 3.0f))
                {
                    int mask = Physics.DefaultRaycastLayers;
                    if (RoundLayerMaskField != null)
                    {
                        object mv = RoundLayerMaskField.GetValue(round);
                        if (mv is int && (int)mv != 0) mask = (int)mv;
                    }
                    else if (ConstantsAndInfoManager.Instance != null)
                    {
                        mask = ConstantsAndInfoManager.Instance.LiveRoundLayerMask;
                    }

                    // Start behind rPos only if already close, guaranteeing we detect the outermost surface even if grazed inside
                    float backOffset = (distNow < 5.5f) ? 3.5f : 0f;
                    Vector3 rayStart = rPos - strikeDir * backOffset;
                    float rayLen = distNow + backOffset + 3.0f;
                    RaycastHit[] hits = Physics.RaycastAll(rayStart, strikeDir, rayLen, mask, QueryTriggerInteraction.Ignore);

                    bool foundSurface = false;
                    float bestDist = float.MaxValue;
                    RaycastHit bestHit = default(RaycastHit);
                    for (int hi = 0; hi < hits.Length; hi++)
                    {
                        Collider col = hits[hi].collider;
                        if (col == null || col.isTrigger) continue;
                        Unit hu = CodeUtils.GetParentUnitFollowAware(col.transform);
                        if (hu != st.TargetUnit || hu == st.Shooter) continue;
                        if (hits[hi].distance < bestDist)
                        {
                            bestDist = hits[hi].distance;
                            bestHit = hits[hi];
                            foundSurface = true;
                        }
                    }

                    if (foundSurface)
                    {
                        float surfaceDist = Vector3.Dot(bestHit.point - rPos, strikeDir);
                        if (surfaceDist <= stepLen * 1.15f)
                        {
                            round.GoalVector = strikeDir;
                            round.transform.rotation = Quaternion.LookRotation(strikeDir);
                            if (surfaceDist < 0.35f)
                            {
                                // Pull strictly outside outer armor plate so HEAT detonates externally, never inside the hull
                                round.transform.position = bestHit.point - strikeDir * 0.85f;
                            }
                            MelonLogger.Msg(string.Format(
                                "[T14Armata][IR-ATGM] Outer armor align: col='{0}' surfDist={1:F2}m step={2:F2}m pulledOut={3}",
                                bestHit.collider != null ? bestHit.collider.name : "null",
                                surfaceDist, stepLen, surfaceDist < 0.35f));
                            Tracks.Remove(round.ID);
                            return;
                        }
                        // Still outside the outer skin by >1 frame: lock nose straight along strikeDir without teleporting
                        round.GoalVector = strikeDir;
                        round.transform.rotation = Quaternion.RotateTowards(
                            round.transform.rotation, Quaternion.LookRotation(strikeDir), 260f * Mathf.Max(dt, 0.016f));
                        if (distNow < st.LastDiveDist) st.LastDiveDist = distNow;
                        return;
                    }
                }
                else if (st.TargetUnit == null && distNow <= Mathf.Max(3.5f, stepLen * 1.15f))
                {
                    round.GoalVector = strikeDir;
                    round.transform.rotation = Quaternion.LookRotation(strikeDir);
                    Tracks.Remove(round.ID);
                    return;
                }

                // Never flip 180° backwards / Yo-Yo if missile grazes past target without collider hit
                if (distNow < 5.5f && Vector3.Dot(strikeDir, round.transform.forward) < 0.1f)
                {
                    Tracks.Remove(round.ID);
                    return;
                }
                if (distNow > st.LastDiveDist + 2.5f && st.LastDiveDist < 12f)
                {
                    Tracks.Remove(round.ID);
                    try { round.Detonate(); } catch { }
                    return;
                }
                if (distNow < st.LastDiveDist) st.LastDiveDist = distNow;

                // Smooth curved nose turn during dive (no sharp kink/snap!) ramping up only near final 35m
                float diveTurnDeg = (distNow < 35f) ? 240f : 90f;
                round.transform.rotation = Quaternion.RotateTowards(
                    round.transform.rotation, Quaternion.LookRotation(goalDir), diveTurnDeg * Mathf.Max(dt, 0.016f));
            }
            else if (toTgt.sqrMagnitude > 0.25f)
            {
                round.transform.rotation = Quaternion.RotateTowards(
                    round.transform.rotation, Quaternion.LookRotation(goalDir), 75f * Mathf.Max(dt, 0.016f));
            }
        }

        private static Vector3 GetRoofAimPoint(Unit u)
        {
            Bounds b;
            if (T14ArmataController.TryGetUnitWorldBounds(u, out b))
            {
                // Solid hull/turret center clamped strictly inside real armor height (ignores tall antennas/empty air above deck!)
                float baseY = u.transform.position.y;
                float clampedY = baseY + Mathf.Clamp(b.center.y - baseY, 0.85f, 1.45f);
                return new Vector3(b.center.x, clampedY, b.center.z);
            }
            return u.transform.position + Vector3.up * 1.15f;
        }

        private static void PruneStale()
        {
            if (Tracks.Count < 8) return;
            List<int> rem = new List<int>();
            foreach (KeyValuePair<int, TrackState> kv in Tracks)
            {
                if (kv.Value == null || kv.Value.Round == null || kv.Value.Round.IsDestroyed || Time.time - kv.Value.LaunchTime > 45f)
                {
                    rem.Add(kv.Key);
                }
            }
            for (int i = 0; i < rem.Count; i++) Tracks.Remove(rem[i]);
        }
    }
}
