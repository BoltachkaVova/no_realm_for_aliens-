using Puzzle.Core.Scripts.Configs;

namespace Puzzle.Core.Scripts.Game.Level.Builder
{
    public class Builder
    {
        private readonly Pool _pool;
        private readonly ColorsConfig _colorsConfig;
        private readonly BuilderConfig _builderConfig;
        
        public Builder(Pool pool,
            ColorsConfig colorsConfig, 
            BuilderConfig builderConfig)
        {
            _pool = pool;
            _colorsConfig = colorsConfig;
            _builderConfig = builderConfig;
        }
    }
}