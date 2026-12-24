using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Level.Base;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TowerDefence.Scripts.Game.Level.Builder
{
    public class Pool : IDisposable
    {
        private readonly Transform _poolRoot;

        private readonly Dictionary<string, Stack<BasePoolObject>>
            _available = new Dictionary<string, Stack<BasePoolObject>>();

        private readonly Dictionary<BasePoolObject, string>
            _used = new Dictionary<BasePoolObject, string>();

        private readonly List<AsyncOperationHandle<GameObject>>
            _handles = new List<AsyncOperationHandle<GameObject>>();

        private bool _disposed;

        public Pool(Transform poolRoot)
        {
            _poolRoot = poolRoot;
        }

        public async UniTask<T> GetAsync<T>(
            AssetReferenceGameObject reference,
            Transform parent) where T : BasePoolObject
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(Pool));

            var key = reference.AssetGUID;

            if (!_available.TryGetValue(key, out var stack))
            {
                stack = new Stack<BasePoolObject>();
                _available.Add(key, stack);
            }

            T instance;

            if (stack.Count > 0)
            {
                instance = (T)stack.Pop();
            }
            else
            {
                instance = await InstantiateAsync<T>(reference);
            }

            instance.transform.SetParent(parent, false);

            _used.Add(instance, key);

            return instance;
        }

        public void Return(BasePoolObject instance)
        {
            if (!_used.Remove(instance, out var key))
                return;

            instance.ReturnToPool();

            var transform = instance.transform;

            transform.SetParent(_poolRoot, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;

            _available[key].Push(instance);
        }
        
        private async UniTask<T> InstantiateAsync<T>(
            AssetReferenceGameObject reference) where T : BasePoolObject
        {
            var handle = Addressables.InstantiateAsync(
                reference.RuntimeKey,
                _poolRoot);

            try
            {
                await handle.Task;

                if (_disposed)
                    throw new ObjectDisposedException(nameof(Pool));

                if (handle.Status != AsyncOperationStatus.Succeeded)
                    throw handle.OperationException;

                var instance = handle.Result;
                instance.SetActive(false);

                if (!instance.TryGetComponent<T>(out var component))
                {
                    throw new InvalidOperationException(
                        $"Prefab {instance.name} has no {typeof(T).Name}");
                }

                _handles.Add(handle);

                return component;
            }
            catch
            {
                if (handle.IsValid())
                    Addressables.Release(handle);

                throw;
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            foreach (var instance in new List<BasePoolObject>(_used.Keys))
                Return(instance);

            foreach (var handle in _handles)
            {
                if (handle.IsValid())
                    Addressables.ReleaseInstance(handle);
            }

            _handles.Clear();
            _available.Clear();
            _used.Clear();
        }
    }
}