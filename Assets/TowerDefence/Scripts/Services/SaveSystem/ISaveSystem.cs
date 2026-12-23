using Cysharp.Threading.Tasks;
using TowerDefence.Scripts.Data.App;

namespace TowerDefence.Scripts.Services.SaveSystem
{
    public interface ISaveSystem
    {
        public GameData GetData { get; }
        public UniTask Initialized();
        public void SaveData(); 
    }
}