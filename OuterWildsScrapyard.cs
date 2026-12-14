using System.Reflection;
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

        private bool _inSolarSystem;
        private bool _engineUpgradeApplied;
        private bool _gyroscopeUpgradeApplied;
        private float _nextCheckTime;
        private INewHorizons _newHorizons;
        private ISlateShipyardAPI _slateShipyard;
        private GameObject _shipyardBody;

        public void Start()
        {
            ModHelper.Console.WriteLine("Outer Wilds Scrapyard loaded.", MessageType.Success);

            _newHorizons = ModHelper.Interaction.TryGetModApi<INewHorizons>("xen.NewHorizons");
            if (_newHorizons == null)
            {
                ModHelper.Console.WriteLine("New Horizons API unavailable; scrapyard content was not loaded.", MessageType.Error);
                return;
            }

            _slateShipyard = ModHelper.Interaction.TryGetModApi<ISlateShipyardAPI>("Locochoco.SlateShipyard");
            if (_slateShipyard == null)
            {
                ModHelper.Console.WriteLine("Slate's Shipyard API unavailable; workshop was not spawned.", MessageType.Error);
                return;
            }

            _newHorizons.GetBodyLoadedEvent().AddListener(OnBodyLoaded);
            _newHorizons.LoadConfigs(this);
            OnCompleteSceneLoad(OWScene.TitleScreen, OWScene.TitleScreen);
            LoadManager.OnCompleteSceneLoad += OnCompleteSceneLoad;
        }

        public void Update()
        {
            if (!_inSolarSystem || _engineUpgradeApplied || Time.unscaledTime < _nextCheckTime) return;
            _nextCheckTime = Time.unscaledTime + 1f;

            var shipLog = Object.FindObjectOfType<ShipLogManager>();
            if (shipLog == null) return;

            var engineBlueprintKnown = shipLog.IsFactRevealed("SCRAPYARD_ENGINE_BLUEPRINT");
            var gyroscopeBlueprintKnown = shipLog.IsFactRevealed("SCRAPYARD_GYROSCOPE_BLUEPRINT");
            if (!engineBlueprintKnown && !gyroscopeBlueprintKnown) return;

            var component = Object.FindObjectOfType<ShipThrusterComponent>();
            if (component == null) return;

            var model = ThrusterModelField.GetValue(component) as ThrusterModel;
            if (model == null) return;

            if (engineBlueprintKnown && !_engineUpgradeApplied)
            {
                var thrust = (float)MaxTranslationalThrustField.GetValue(model);
                MaxTranslationalThrustField.SetValue(model, thrust * 1.25f);
                _engineUpgradeApplied = true;
                ModHelper.Console.WriteLine("Nomai engine design installed: translational thrust increased by 25%.", MessageType.Success);
            }

            if (gyroscopeBlueprintKnown && !_gyroscopeUpgradeApplied)
            {
                var thrust = (float)MaxRotationalThrustField.GetValue(model);
                MaxRotationalThrustField.SetValue(model, thrust * 1.2f);
                _gyroscopeUpgradeApplied = true;
                ModHelper.Console.WriteLine("Owlk-derived gyroscope design installed: rotational thrust increased by 20%.", MessageType.Success);
            }
        }

        private void OnBodyLoaded(string bodyName)
        {
            if (bodyName == "Scrapyard Relay") SpawnShipyard(bodyName);
        }

        private void SpawnShipyard(string bodyName)
        {
            var body = _newHorizons.GetPlanet(bodyName);
            if (body == null || body == _shipyardBody) return;

            _slateShipyard.SpawnShipyard(
                body.transform,
                new Vector3(0f, 0f, 80f),
                new Vector3(90f, 0f, 0f));
            _shipyardBody = body;
            ModHelper.Console.WriteLine("Slate's shipyard spawned on Scrapyard Relay.", MessageType.Success);
        }

        public void OnCompleteSceneLoad(OWScene previousScene, OWScene newScene)
        {
            _inSolarSystem = newScene == OWScene.SolarSystem;
            _engineUpgradeApplied = false;
            _gyroscopeUpgradeApplied = false;
            _nextCheckTime = 0f;
            if (_inSolarSystem) SpawnShipyard("Scrapyard Relay");
        }

        public void OnDestroy()
        {
            LoadManager.OnCompleteSceneLoad -= OnCompleteSceneLoad;
            if (_newHorizons != null) _newHorizons.GetBodyLoadedEvent().RemoveListener(OnBodyLoaded);
        }
    }
}
