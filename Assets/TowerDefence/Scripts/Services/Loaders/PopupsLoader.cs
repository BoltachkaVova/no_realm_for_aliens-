using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.UI.Base.Popup;
using TowerDefence.Scripts.UI.Configs;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TowerDefence.Scripts.Services.Loaders
{
    public class PopupsLoader
    {
        private readonly AddressablePopupsConfig _config;

        private readonly Dictionary<TypePopup, AsyncOperationHandle<GameObject>> _handles
            = new Dictionary<TypePopup, AsyncOperationHandle<GameObject>>();

        private readonly Dictionary<TypePopup, BasePopup> _instances
            = new Dictionary<TypePopup, BasePopup>();

        private bool _isLoad;
        private int _releaseVersion;

        public PopupsLoader(AddressablePopupsConfig config)
        {
            _config = config;
        }

        public bool IsInstancePopup(TypePopup typePopup)
        {
            return _instances.ContainsKey(typePopup);
        }

        public bool IsGetNextPopup() => !_isLoad;

        public async UniTask<T> GetPopup<T>(TypePopup typePopup,
            Transform parent) where T : BasePopup
        {
            _isLoad = true;
            if (_instances.TryGetValue(typePopup, out var cached))
            {
                _isLoad = false;
                return cached as T;
            }

            var reference = _config.GetPopup(typePopup);
            if (reference == null)
            {
                _isLoad = false;
                return null;
            }

            var releaseVersion = _releaseVersion;
            AsyncOperationHandle<GameObject> handle = default;
            GameObject instance = null;
            var cachedInstance = false;

            try
            {
                handle = reference.LoadAssetAsync<GameObject>();
                await handle.ToUniTask();

                if (releaseVersion != _releaseVersion)
                    return null;

                instance = Object.Instantiate(handle.Result, parent);
                instance.SetActive(false);
                var popup = instance.GetComponent<T>();
                if (popup == null || releaseVersion != _releaseVersion)
                    return null;

                _handles[typePopup] = handle;
                _instances[typePopup] = popup;
                cachedInstance = true;
                return popup;
            }
            finally
            {
                _isLoad = false;
                if (!cachedInstance)
                {
                    if (instance != null)
                        Object.Destroy(instance);
                    if (handle.IsValid())
                        Addressables.Release(handle);
                }
            }
        }

        public void ReleasePopup(TypePopup typePopup)
        {
            if (_instances.TryGetValue(typePopup, out var popup))
            {
                if (popup != null)
                    Object.Destroy(popup.gameObject);
                _instances.Remove(typePopup);
            }

            if (!_handles.TryGetValue(typePopup, out var handle)) return;

            Addressables.Release(handle);
            _handles.Remove(typePopup);
        }

        public void ReleaseAll()
        {
            ++_releaseVersion;
            foreach (var popup in _instances.Values)
                if (popup != null)
                    Object.Destroy(popup.gameObject);

            foreach (var handle in _handles.Values)
                Addressables.Release(handle);

            _instances.Clear();
            _handles.Clear();
        }
    }
}
