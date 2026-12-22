using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Puzzle.Core.Scripts.Configs
{
    [CreateAssetMenu(fileName = "PrefabsConfig", menuName = "Configs/Game/PrefabsConfig", order = 0)]
    public class PrefabsConfig : ScriptableObject
    {
        [SerializeField] private AssetReferenceGameObject cubePrefab;
        
        public AssetReferenceGameObject CubePrefab => cubePrefab;
    }
}