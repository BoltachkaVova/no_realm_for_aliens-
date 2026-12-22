using System;
using Puzzle.Core.Scripts.Game.Level;
using Puzzle.Core.Scripts.Game.Level.Builder;
using Puzzle.Core.Scripts.Services.Loaders;
using Puzzle.Core.Scripts.UI;
using Puzzle.Core.Scripts.UI.Game;

namespace Puzzle.Core.Scripts.Game
{
    public class GameSession : IDisposable
    {
        public LevelController LevelController { get; }
        public GameUI GameUI { get; }

        private readonly Pool _pool;
        private readonly PopupsLoader _popupsLoader;

        public GameSession(LevelController levelController, GameUI gameUI,
            Pool pool, PopupsLoader popupsLoader)
        {
            LevelController = levelController;
            GameUI = gameUI;
            _pool = pool;
            _popupsLoader = popupsLoader;
        }

        public void Dispose()
        {
            GameUI.Unbind();
            _pool.ReturnAll();
            _popupsLoader.ReleaseAll();
        }
    }
}