using System;
using TowerDefence.Scripts.UI.Base.Popup;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.UI.Configs
{
    [CreateAssetMenu(fileName = "AddressablePopupsConfig",
        menuName = "Configs/UI/AddressablePopupsConfig", order = 0)]
    public class AddressablePopupsConfig : ScriptableObject
    {
        [SerializeField] private PopupAddress[] popups;

        public AssetReferenceGameObject GetPopup(TypePopup typePopup)
        {
            foreach (var popup in popups)
            {
                if (popup.TypePopup == typePopup)
                    return popup.Reference;
            }

            return null;
        }
    }
    
    [Serializable]
    public struct PopupAddress
    {
        public TypePopup TypePopup;
        public AssetReferenceGameObject Reference;
    }
}