using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace TowerDefence.Scripts.Services.Loaders
{
    public class ScenesLoader
    {
        private static readonly Dictionary<TypeScene, string> Scenes
            = new Dictionary<TypeScene, string>
            {
                { TypeScene.Game, "GameScene" },
                { TypeScene.Lobby, "LobbyScene" },
            };

        private AsyncOperationHandle<SceneInstance> _current;

        public async UniTask<Scene> LoadScene(TypeScene type)
        {
            var key = Scenes[type];

            var handle = Addressables.LoadSceneAsync(key, LoadSceneMode.Additive);
            await handle.ToUniTask();

            var scene = handle.Result.Scene;
            SceneManager.SetActiveScene(scene);

            if (_current.IsValid())
                await Addressables.UnloadSceneAsync(_current).ToUniTask();

            _current = handle;
            return scene;
        }
    }

    public enum TypeScene
    {
        Game,
        Lobby,
        Bonus
    }
}