using TowerDefence.Scripts.Game.Configs.Altar;
using TowerDefence.Scripts.Game.Level.Base;

namespace TowerDefence.Scripts.Game.Level.Altars
{
    public class Altar : BasePoolObject
    {
        public AltarLevel Level { get; private set; }
        public void Initialize(AltarLevel level) => Level = level;
    }
}