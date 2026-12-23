using System;
using UnityEngine;

namespace TowerDefence.Scripts.UI.Base.Popup
{
    [Serializable]
    public class BehaviourPopup
    {
        [SerializeField] private bool isClosedEvent;
        [SerializeField] private bool isPausedGame;
        [SerializeField] private bool isDestroyed;
        
        [SerializeField] private TypePopup typePopup;

        public bool IsClosedEvent => isClosedEvent;
        public bool IsPausedGame => isPausedGame;
        public bool IsDestroyed => isDestroyed;
        public TypePopup Type => typePopup;
    }
}