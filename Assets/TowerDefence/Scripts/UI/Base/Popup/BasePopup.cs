using System;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefence.Scripts.UI.Base.Popup
{
    public abstract class BasePopup : MonoBehaviour
    {
        [SerializeField] private BehaviourPopup behaviourPopup;
        [SerializeField] private Button closeButton;
        public bool IsClosed { get; private set; } = true;

        public BehaviourPopup Behaviour => behaviourPopup;

        public event Action<TypePopup> ClosePopup;
      
        public abstract void Construct(params object[] objects);
        
        protected virtual void Awake()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(Close);
        }

        protected virtual void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(Close);
        }

        public virtual void Open()
        {
            IsClosed = false;
            gameObject.SetActive(true);
        }

        protected virtual void Close()
        {
            if (IsClosed) return;
            IsClosed = true;

            gameObject.SetActive(false);
            if (Behaviour.IsClosedEvent)
                ClosePopup?.Invoke(behaviourPopup.Type);
        }
    }
}