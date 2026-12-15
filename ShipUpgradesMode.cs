using System;
using System.Collections.Generic;
using CustomShipLogModes.API;
using UnityEngine;
using UnityEngine.UI;

namespace CoderKearns.OuterWildsScrapyard
{
    internal static class UpgradeConditions
    {
        public const string EngineHeld = "SCRAPYARD_ENGINE_HELD";
        public const string EngineUnlocked = "SCRAPYARD_ENGINE_UNLOCKED";
        public const string EngineEnabled = "SCRAPYARD_ENGINE_ENABLED";
        public const string GyroscopeHeld = "SCRAPYARD_GYROSCOPE_HELD";
        public const string GyroscopeUnlocked = "SCRAPYARD_GYROSCOPE_UNLOCKED";
        public const string GyroscopeEnabled = "SCRAPYARD_GYROSCOPE_ENABLED";
        public const string StealthEngineHeld = "SCRAPYARD_STEALTH_ENGINE_HELD";
        public const string StealthEngineUnlocked = "SCRAPYARD_STEALTH_ENGINE_UNLOCKED";
        public const string StealthEngineEnabled = "SCRAPYARD_STEALTH_ENGINE_ENABLED";
        public const string HullArmorHeld = "SCRAPYARD_HULL_ARMOR_HELD";
        public const string HullArmorUnlocked = "SCRAPYARD_HULL_ARMOR_UNLOCKED";
        public const string HullArmorEnabled = "SCRAPYARD_HULL_ARMOR_ENABLED";
        public const string ScoutCannonHeld = "SCRAPYARD_SCOUT_CANNON_HELD";
        public const string ScoutCannonUnlocked = "SCRAPYARD_SCOUT_CANNON_UNLOCKED";
        public const string ScoutCannonEnabled = "SCRAPYARD_SCOUT_CANNON_ENABLED";
    }

    public class ShipUpgradesMode : ShipLogMode
    {
        public const string ModeName = "Ship Upgrades";

        private ICustomShipLogModesAPI _api;
        private MonoBehaviour _itemList;
        private ScreenPromptList _upperRightPromptList;
        private ScreenPrompt _togglePrompt;
        private readonly List<string> _visibleUpgradeConditions = new List<string>();
        private readonly List<string> _visibleUpgradeDescriptions = new List<string>();
        private bool _promptAdded;

        internal void Configure(ICustomShipLogModesAPI api, MonoBehaviour itemList)
        {
            _api = api;
            _itemList = itemList;
        }

        public override void Initialize(ScreenPromptList centerPromptList, ScreenPromptList upperRightPromptList, OWAudioSource oneShotSource)
        {
            _upperRightPromptList = upperRightPromptList;
            _togglePrompt = new ScreenPrompt(InputLibrary.interact, "Toggle upgrade");
            _api.ItemListSetName(_itemList, ModeName);
        }

        public override void EnterMode(string entryID = "", List<ShipLogFact> revealQueue = null)
        {
            _api.ItemListOpen(_itemList);
            RefreshItems();
            UpdatePrompt();
        }

        public override void ExitMode()
        {
            _api.ItemListClose(_itemList);
            if (_promptAdded)
            {
                Locator.GetPromptManager().RemoveScreenPrompt(_togglePrompt);
                _promptAdded = false;
            }
        }

        public override void OnEnterComputer() { }
        public override void OnExitComputer() { }

        public override void UpdateMode()
        {
            if (_api.ItemListUpdateList(_itemList) != 0) UpdateDescription();
            if (_visibleUpgradeConditions.Count == 0 || !OWInput.IsNewlyPressed(InputLibrary.interact)) return;

            int index = _api.ItemListGetSelectedIndex(_itemList);
            if (index < 0 || index >= _visibleUpgradeConditions.Count) return;

            string enabledCondition = _visibleUpgradeConditions[index];
            PlayerData.SetPersistentCondition(enabledCondition, !PlayerData.GetPersistentCondition(enabledCondition));
            RefreshItems();
        }

        public override bool AllowModeSwap() => true;
        public override bool AllowCancelInput() => true;
        public override string GetFocusedEntryID() => string.Empty;

        private void RefreshItems()
        {
            int selectedIndex = _api.ItemListGetSelectedIndex(_itemList);
            _visibleUpgradeConditions.Clear();
            _visibleUpgradeDescriptions.Clear();
            var items = new List<Tuple<string, bool, bool, bool>>();

            AddUpgrade(items, "Nomai engine thrust", "Doubles engine thrust power.", UpgradeConditions.EngineUnlocked, UpgradeConditions.EngineEnabled);
            AddUpgrade(items, "Owlk gyroscope", "Increases rotational thrust by 20%.", UpgradeConditions.GyroscopeUnlocked, UpgradeConditions.GyroscopeEnabled);
            AddUpgrade(items, "Stealth engine", "Mutes ship thruster audio without reducing thrust.", UpgradeConditions.StealthEngineUnlocked, UpgradeConditions.StealthEngineEnabled);
            AddUpgrade(items, "Hull armor", "Halves the impact speed used in ship collision damage checks.", UpgradeConditions.HullArmorUnlocked, UpgradeConditions.HullArmorEnabled);
            AddUpgrade(items, "Scout cannon", "Launches the scout at four times normal speed and stuns anglerfish on impact.", UpgradeConditions.ScoutCannonUnlocked, UpgradeConditions.ScoutCannonEnabled);

            if (items.Count == 0)
            {
                items.Add(Tuple.Create("Find blueprints to unlock upgrades", false, false, false));
                _visibleUpgradeDescriptions.Add("Find blueprints and tell Slate to unlock ship upgrades.");
            }
            selectedIndex = Mathf.Clamp(selectedIndex, 0, items.Count - 1);
            _api.ItemListSetItems(_itemList, items);
            _api.ItemListSetSelectedIndex(_itemList, selectedIndex);
            _api.ItemListUpdateListUI(_itemList);
            UpdateDescription();
        }

        private void UpdateDescription()
        {
            _api.ItemListDescriptionFieldClear(_itemList);
            int selectedIndex = _api.ItemListGetSelectedIndex(_itemList);
            if (selectedIndex >= 0 && selectedIndex < _visibleUpgradeDescriptions.Count)
            {
                _api.ItemListDescriptionFieldGetNextItem(_itemList).DisplayText(_visibleUpgradeDescriptions[selectedIndex]);
            }
        }

        private void AddUpgrade(List<Tuple<string, bool, bool, bool>> items, string label, string description, string unlockedCondition, string enabledCondition)
        {
            if (!PlayerData.GetPersistentCondition(unlockedCondition)) return;

            bool enabled = PlayerData.GetPersistentCondition(enabledCondition);
            _visibleUpgradeConditions.Add(enabledCondition);
            _visibleUpgradeDescriptions.Add(description);
            items.Add(Tuple.Create(label + (enabled ? ": ON" : ": OFF"), false, false, false));
        }

        private void UpdatePrompt()
        {
            bool shouldShow = _visibleUpgradeConditions.Count > 0;
            if (shouldShow == _promptAdded) return;

            if (shouldShow)
            {
                Locator.GetPromptManager().AddScreenPrompt(_togglePrompt, _upperRightPromptList, TextAnchor.MiddleRight);
            }
            else
            {
                Locator.GetPromptManager().RemoveScreenPrompt(_togglePrompt);
            }
            _promptAdded = shouldShow;
        }
    }
}
