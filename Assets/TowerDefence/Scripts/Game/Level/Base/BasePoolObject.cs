using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Base
{
    public abstract class BasePoolObject : MonoBehaviour
    {
        public bool IsUsed { get; protected set; }
        
        public virtual void Setup()
        {
            IsUsed = true;
            gameObject.SetActive(true);
        }

        public virtual void ReturnToPool()
        {
            IsUsed = false;
            gameObject.SetActive(false);
            transform.localPosition = Vector3.zero;
        }
    }
}