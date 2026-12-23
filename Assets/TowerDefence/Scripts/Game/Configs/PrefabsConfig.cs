using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TowerDefence.Scripts.Game.Configs
{
    [CreateAssetMenu(fileName = "PrefabsConfig", menuName = "Configs/Game/PrefabsConfig", order = 0)]
    public class PrefabsConfig : ScriptableObject
    {
        [Header("Cells")]
        [SerializeField] private AssetReferenceGameObject heroesCellPrefab;
        [SerializeField] private AssetReferenceGameObject altarCellPrefab;
        public AssetReferenceGameObject HeroesCellPrefab => heroesCellPrefab;
        public AssetReferenceGameObject AltarCellPrefab => altarCellPrefab;
    }
}