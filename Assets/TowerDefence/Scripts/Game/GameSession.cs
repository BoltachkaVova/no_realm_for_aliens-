using System;
using TowerDefence.Scripts.Game.Level;
using TowerDefence.Scripts.Game.Level.Builder;
using TowerDefence.Scripts.Game.Loop;
using TowerDefence.Scripts.Services.Loaders;
using TowerDefence.Scripts.UI;
using TowerDefence.Scripts.UI.Game;

namespace TowerDefence.Scripts.Game
{
    public class GameSession : IDisposable
    {
        public LevelController LevelController { get; }
        public GameUI GameUI { get; }
        public GameLoop Loop { get; }

        private readonly Pool _pool;
        private readonly PopupsLoader _popupsLoader;

        public GameSession(LevelController levelController, GameUI gameUI,
            Pool pool, PopupsLoader popupsLoader, GameLoop loop)
        {
            LevelController = levelController;
            GameUI = gameUI;
            Loop = loop;
            _pool = pool;
            _popupsLoader = popupsLoader;
        }

        public void Dispose()
        {
            Loop.Clear();
            GameUI.Unbind();
            _pool.ReturnAll();
            _popupsLoader.ReleaseAll();
        }
    }
}