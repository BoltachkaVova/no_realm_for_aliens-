using TowerDefence.Scripts.Game.Configs;
using TowerDefence.Scripts.Game.Loop;

namespace TowerDefence.Scripts.Game.Level.Builder
{
    public class Builder
    {
        private readonly Pool _pool;
        private readonly BuilderConfig _builderConfig;
        private readonly GameLoop _gameLoop;
        
        public Builder(Pool pool,
            BuilderConfig builderConfig,
            GameLoop gameLoop)
        {
            _pool = pool;
            _builderConfig = builderConfig;
            _gameLoop = gameLoop;
        }
    }
}