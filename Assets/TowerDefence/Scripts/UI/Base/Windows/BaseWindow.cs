using System;
using System.Collections.Generic;
using TowerDefence.Scripts.UI.Base.Popup;
using UnityEngine;

namespace TowerDefence.Scripts.UI.Base.Windows
{
    public abstract class BaseWindow : MonoBehaviour
    {
        [SerializeField] private TypeWindow typeWindow;

        public TypeWindow Window => typeWindow;
        protected Queue<BasePopup> _queuePopups = new Queue<BasePopup>();
        
        public event Action CloseEvent;
        public Action<TypePopup> DestroyPopupEvent; 
        
        public void EnqueuePopup(BasePopup popup) => _queuePopups.Enqueue(popup);
        
        public virtual void Open()
        {
            gameObject.SetActive(true);
        }
        
        public virtual void Close()
        {
            gameObject.SetActive(false);
            CloseEvent?.Invoke();
        }
    }
}