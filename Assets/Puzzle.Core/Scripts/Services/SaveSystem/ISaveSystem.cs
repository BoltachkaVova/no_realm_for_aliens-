using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Data.App;

namespace Puzzle.Core.Scripts.Services.SaveSystem
{
    public interface ISaveSystem
    {
        public GameData GetData { get; }
        public UniTask Initialized();
        public void SaveData(); 
    }
}