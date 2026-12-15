using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Object = UnityEngine.Object;
using CustomShipLogModes.API;
using HarmonyLib;
using OWML.Common;
using OWML.ModHelper;
using UnityEngine;

namespace CoderKearns.OuterWildsScrapyard
{
    public class OuterWildsScrapyard : ModBehaviour
    {
        private static readonly FieldInfo ThrusterModelField =
            typeof(ShipThrusterComponent).GetField("_thrusterModel", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo MaxTranslationalThrustField =
            typeof(ThrusterModel).GetField("_maxTranslationalThrust", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo MaxRotationalThrustField =
            typeof(ThrusterModel).GetField("_maxRotationalThrust", BindingFlags.Instance | BindingFlags.NonPublic);
        internal static readonly FieldInfo[] ThrusterAudioSources =
            typeof(ShipThrusterAudio).GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
                .Where(field => field.FieldType == typeof(OWAudioSource))
                .ToArray();
        internal static readonly FieldInfo AnglerBodyField =
            typeof(AnglerfishController).GetField("_anglerBody", BindingFlags.Instance | BindingFlags.NonPublic);
        internal static readonly FieldInfo AnglerStunTimerField =
            typeof(AnglerfishController).GetField("_stunTimer", BindingFlags.Instance | BindingFlags.NonPublic);
        internal static readonly Type AnglerStateType =
            typeof(AnglerfishController).GetNestedType("AnglerState", BindingFlags.Public | BindingFlags.NonPublic);
        internal static readonly MethodInfo ChangeAnglerStateMethod =
            typeof(AnglerfishController).GetMethod("ChangeState", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        internal static readonly object[] StunnedStateArgument =
            { Enum.Parse(AnglerStateType, "Stunned") };
        internal static readonly FieldInfo ImpactSpeedField =
            typeof(ImpactData).GetField("speed", BindingFlags.Instance | BindingFlags.Public);

        internal static OuterWildsScrapyard Instance { get; private set; }

        private ICustomShipLogModesAPI _shipLogModes;
        private INewHorizons _newHorizons;
        private bool _strangerBlueprintChecked;
        private bool _inSolarSystem;
        private bool _modeSetupRequested;
        private float _nextCheckTime;
        private ThrusterModel _cachedModel;
        private float _baseTranslationalThrust;
        private float _baseRotationalThrust;
        private Material _shipHullMaterial;
        private int _appliedShipColor = -1;

        public void Start()
        {
            Instance = this;
            ModHelper.Console.WriteLine("Outer Wilds Scrapyard loaded.", MessageType.Success);

            var newHorizons = ModHelper.Interaction.TryGetModApi<INewHorizons>("xen.NewHorizons");
            if (newHorizons == null)
            {
                ModHelper.Console.WriteLine("New Horizons API unavailable; blueprint content was not loaded.", MessageType.Error);
                return;
            }

            _newHorizons = newHorizons;
            newHorizons.LoadConfigs(this);
            _shipLogModes = ModHelper.Interaction.TryGetModApi<ICustomShipLogModesAPI>("dgarro.CustomShipLogModes");
            if (_shipLogModes == null)
            {
                ModHelper.Console.WriteLine("Custom Ship Log Modes API unavailable; Ship Upgrades mode was not registered.", MessageType.Error);
            }

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
            LoadManager.OnStartSceneLoad += OnStartSceneLoad;
            LoadManager.OnCompleteSceneLoad += OnCompleteSceneLoad;
        }

        public void Update()
        {
            LoadStrangerBlueprintWhenDlcIsOwned();
            if (!_inSolarSystem || Time.unscaledTime < _nextCheckTime) return;
            _nextCheckTime = Time.unscaledTime + 1f;

            ApplyShipColor();

            var component = Object.FindObjectOfType<ShipThrusterComponent>();
            if (component == null) return;

            var model = ThrusterModelField.GetValue(component) as ThrusterModel;
            if (model == null) return;

            if (model != _cachedModel)
            {
                _cachedModel = model;
                _baseTranslationalThrust = (float)MaxTranslationalThrustField.GetValue(model);
                _baseRotationalThrust = (float)MaxRotationalThrustField.GetValue(model);
            }

            bool engineEnabled = PlayerData.GetPersistentCondition(UpgradeConditions.EngineUnlocked) &&
                                 PlayerData.GetPersistentCondition(UpgradeConditions.EngineEnabled);
            bool gyroscopeEnabled = PlayerData.GetPersistentCondition(UpgradeConditions.GyroscopeUnlocked) &&
                                    PlayerData.GetPersistentCondition(UpgradeConditions.GyroscopeEnabled);

            SetThrust(MaxTranslationalThrustField, model, _baseTranslationalThrust, engineEnabled ? 2f : 1f);
            SetThrust(MaxRotationalThrustField, model, _baseRotationalThrust, gyroscopeEnabled ? 1.2f : 1f);
        }

        private void LoadStrangerBlueprintWhenDlcIsOwned()
        {
            if (_newHorizons == null || _strangerBlueprintChecked) return;

            var ownership = EntitlementsManager.IsDlcOwned();
            if (ownership == EntitlementsManager.AsyncOwnershipStatus.NotReady) return;

            _strangerBlueprintChecked = true;
            if (ownership != EntitlementsManager.AsyncOwnershipStatus.Owned) return;

            string configPath = Path.Combine(ModHelper.Manifest.ModFolderPath, "optional", "stranger.json");
            _newHorizons.CreatePlanet(File.ReadAllText(configPath), this);
        }

        private static void SetThrust(FieldInfo field, ThrusterModel model, float baseline, float multiplier)
        {
            float desired = baseline * multiplier;
            float current = (float)field.GetValue(model);
            if (!Mathf.Approximately(current, desired)) field.SetValue(model, desired);
        }

        internal void ApplyShipColor()
        {
            if (!PlayerData.GetPersistentCondition(UpgradeConditions.ShipColorUnlocked)) return;

            Transform ship = Locator.GetShipTransform();
            if (ship == null) return;

            Transform hull = ship.Find("Module_Cabin/Geo_Cabin/Cabin_Geometry/Cabin_Exterior");
            MeshRenderer renderer = hull == null ? null : hull.GetComponent<MeshRenderer>();
            if (renderer == null) return;

            if (_shipHullMaterial == null)
            {
                Material[] materials = renderer.sharedMaterials;
                if (materials.Length <= 3) return;
                _shipHullMaterial = materials[3];
            }

            int colorIndex = ShipColorCustomization.CurrentIndex();
            if (_appliedShipColor == colorIndex) return;

            _shipHullMaterial.SetColor("_Color", ShipColorCustomization.CurrentColor);
            _appliedShipColor = colorIndex;
        }

        internal void SetupShipUpgradesMode()
        {
            if (_modeSetupRequested || _shipLogModes == null) return;
            _modeSetupRequested = true;

            _shipLogModes.ItemListMake(false, true, itemList =>
            {
                var mode = itemList.gameObject.AddComponent<ShipUpgradesMode>();
                mode.Configure(_shipLogModes, itemList);
                _shipLogModes.AddMode(mode, () => true, () => ShipUpgradesMode.ModeName);
            });
        }

        private void OnStartSceneLoad(OWScene previousScene, OWScene newScene)
        {
            _modeSetupRequested = false;
            _shipHullMaterial = null;
            _appliedShipColor = -1;
        }

        private void OnCompleteSceneLoad(OWScene previousScene, OWScene newScene)
        {
            _inSolarSystem = newScene == OWScene.SolarSystem;
            _nextCheckTime = 0f;
        }

        public void OnDestroy()
        {
            LoadManager.OnStartSceneLoad -= OnStartSceneLoad;
            LoadManager.OnCompleteSceneLoad -= OnCompleteSceneLoad;
            if (Instance == this) Instance = null;
        }
    }

    [HarmonyPatch(typeof(ShipNoiseMaker), "Update")]
    internal static class StealthEngineNoisePatch
    {
        private static readonly FieldInfo NoiseRadiusField =
            typeof(NoiseMaker).GetField("_noiseRadius", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo ImpactNoiseRadiusField =
            typeof(ShipNoiseMaker).GetField("_impactNoiseRadius", BindingFlags.Instance | BindingFlags.NonPublic);

        [HarmonyPostfix]
        private static void UpdatePostfix(ShipNoiseMaker __instance)
        {
            if (!PlayerData.GetPersistentCondition(UpgradeConditions.StealthEngineUnlocked) ||
                !PlayerData.GetPersistentCondition(UpgradeConditions.StealthEngineEnabled)) return;

            float impactNoiseRadius = (float)ImpactNoiseRadiusField.GetValue(__instance);
            NoiseRadiusField.SetValue(__instance, impactNoiseRadius);
        }
    }

    [HarmonyPatch(typeof(ShipThrusterAudio), "Update")]
    internal static class StealthEngineAudioPatch
    {
        [HarmonyPostfix]
        private static void UpdatePostfix(ShipThrusterAudio __instance)
        {
            bool stealthEnabled = PlayerData.GetPersistentCondition(UpgradeConditions.StealthEngineUnlocked) &&
                                  PlayerData.GetPersistentCondition(UpgradeConditions.StealthEngineEnabled);
            for (int i = 0; i < OuterWildsScrapyard.ThrusterAudioSources.Length; i++)
            {
                var source = OuterWildsScrapyard.ThrusterAudioSources[i].GetValue(__instance) as OWAudioSource;
                if (source != null) source.mute = stealthEnabled;
            }
        }
    }

    [HarmonyPatch(typeof(ShipDamageController), "OnImpact")]
    internal static class HullArmorPatch
    {
        [HarmonyPrefix]
        private static void OnImpactPrefix(ImpactData __0)
        {
            if (PlayerData.GetPersistentCondition(UpgradeConditions.HullArmorUnlocked) &&
                PlayerData.GetPersistentCondition(UpgradeConditions.HullArmorEnabled))
            {
                OuterWildsScrapyard.ImpactSpeedField.SetValue(__0, __0.speed * 0.5f);
            }
        }
    }

    [HarmonyPatch(typeof(SurveyorProbe), nameof(SurveyorProbe.Launch))]
    internal static class ScoutCannonLaunchPatch
    {
        [HarmonyPrefix]
        private static void LaunchPrefix(ref Vector3 __1)
        {
            if (!PlayerData.GetPersistentCondition(UpgradeConditions.ScoutCannonUnlocked) ||
                !PlayerData.GetPersistentCondition(UpgradeConditions.ScoutCannonEnabled)) return;

            Vector3 inheritedVelocity = Locator.GetPlayerTransform().GetAttachedOWRigidbody(false).GetVelocity();
            __1 = inheritedVelocity + (__1 - inheritedVelocity) * 4f;
        }
    }

    [HarmonyPatch(typeof(AnglerfishController), "OnImpact")]
    internal static class ScoutCannonImpactPatch
    {
        [HarmonyPostfix]
        private static void OnImpactPostfix(AnglerfishController __instance, ImpactData __0)
        {
            bool scoutHit = __0.thisBody != null && __0.thisBody.GetComponent<SurveyorProbe>() != null ||
                            __0.otherBody != null && __0.otherBody.GetComponent<SurveyorProbe>() != null;
            if (!scoutHit ||
                !PlayerData.GetPersistentCondition(UpgradeConditions.ScoutCannonUnlocked) ||
                !PlayerData.GetPersistentCondition(UpgradeConditions.ScoutCannonEnabled)) return;

            var body = OuterWildsScrapyard.AnglerBodyField.GetValue(__instance) as OWRigidbody;
            if (body != null)
            {
                Vector3 knockback = (body.GetWorldCenterOfMass() - __0.point).normalized * __0.speed * 2f;
                body.AddImpulse(knockback);
            }

            OuterWildsScrapyard.ChangeAnglerStateMethod.Invoke(__instance, OuterWildsScrapyard.StunnedStateArgument);
            OuterWildsScrapyard.AnglerStunTimerField.SetValue(__instance, 5f);
        }
    }

    [HarmonyPatch(typeof(ShipLogController), nameof(ShipLogController.LateInitialize))]
    internal static class ShipUpgradesModePatch
    {
        [HarmonyPostfix]
        private static void LateInitializePostfix()
        {
            OuterWildsScrapyard.Instance?.SetupShipUpgradesMode();
        }
    }
}
