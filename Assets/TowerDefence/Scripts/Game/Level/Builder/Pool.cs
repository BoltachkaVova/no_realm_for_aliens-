using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Level.Base;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Level.Builder
{
    public class Pool
    {
        private readonly PrefabsConfig _prefabsConfig;
        
        private readonly Transform _transform;
        private List<BasePoolObject> _usedPoolObjects = new List<BasePoolObject>();

        public Pool(PrefabsConfig prefabsConfig, Transform transform)
        {
            _prefabsConfig = prefabsConfig;
            _transform = transform;
        }

        private async UniTask<T> InstantiateAsync<T>(AssetReference reference,
            Transform parent) where T : BasePoolObject
        {
            var handle = reference.InstantiateAsync(parent);
            await handle.Task;

            var gameObject = handle.Result;
            gameObject.SetActive(false);
            var component = gameObject.GetComponent<T>();

            return component;
        }

        public void ReturnAll()
        {
            foreach (var poolObject in _usedPoolObjects)
            {
                poolObject.ReturnToPool();

                var transform = poolObject.transform;
                transform.SetParent(_transform);
                transform.position = Vector3.zero;
            }

            _usedPoolObjects.Clear();
        }
    }
}