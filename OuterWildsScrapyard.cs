using System.Linq;
using System.Reflection;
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

        internal static OuterWildsScrapyard Instance { get; private set; }

        private ICustomShipLogModesAPI _shipLogModes;
        private bool _inSolarSystem;
        private bool _modeSetupRequested;
        private float _nextCheckTime;
        private ThrusterModel _cachedModel;
        private float _baseTranslationalThrust;
        private float _baseRotationalThrust;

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
            if (!_inSolarSystem || Time.unscaledTime < _nextCheckTime) return;
            _nextCheckTime = Time.unscaledTime + 1f;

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

        private static void SetThrust(FieldInfo field, ThrusterModel model, float baseline, float multiplier)
        {
            float desired = baseline * multiplier;
            float current = (float)field.GetValue(model);
            if (!Mathf.Approximately(current, desired)) field.SetValue(model, desired);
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
