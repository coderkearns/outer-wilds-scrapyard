using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CustomShipLogModes.API
{
    public interface ICustomShipLogModesAPI
    {
        void AddMode(ShipLogMode mode, Func<bool> isEnabledSupplier, Func<string> nameSupplier);
        void ItemListMake(bool usePhoto, bool useDescField, Action<MonoBehaviour> callback);
        void ItemListMake(bool usePhotoAndDescField, Action<MonoBehaviour> callback);
        void ItemListOpen(MonoBehaviour itemList);
        void ItemListClose(MonoBehaviour itemList);
        int ItemListUpdateList(MonoBehaviour itemList);
        void ItemListUpdateListUI(MonoBehaviour itemList);
        void ItemListSetName(MonoBehaviour itemList, string nameValue);
        void ItemListSetItems(MonoBehaviour itemList, List<Tuple<string, bool, bool, bool>> items);
        int ItemListGetSelectedIndex(MonoBehaviour itemList);
        void ItemListSetSelectedIndex(MonoBehaviour itemList, int index);
        Image ItemListGetPhoto(MonoBehaviour itemList);
        Text ItemListGetQuestionMark(MonoBehaviour itemList);
        void ItemListDescriptionFieldClear(MonoBehaviour itemList);
        ShipLogFactListItem ItemListDescriptionFieldGetNextItem(MonoBehaviour itemList);
        void ItemListMarkHUDRootEnable(MonoBehaviour itemList, bool enable);
        ScreenPromptList ItemListMarkHUDGetPromptList(MonoBehaviour itemList);
        List<ShipLogEntryListItem> ItemListGetItemsUI(MonoBehaviour itemList);
        int ItemListGetIndexUI(MonoBehaviour itemList, int index);
    }
}
