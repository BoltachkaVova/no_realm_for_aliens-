using System;
using TowerDefence.Scripts.Game.Level;
using TowerDefence.Scripts.Game.Level.Boosters;
using TowerDefence.Scripts.Game.Level.Builder;
using TowerDefence.Scripts.Game.Level.Rounds;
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
        
        public CellInteraction CellInteraction { get; }
        public RoundsController Rounds { get; }
        public BoostersController Boosters { get; }

        private readonly Pool _pool;
        private readonly PopupsLoader _popupsLoader;

        public GameSession(LevelController levelController, GameUI gameUI,
            Pool pool, PopupsLoader popupsLoader, GameLoop loop, 
            CellInteraction cellInteraction, RoundsController rounds,
            BoostersController boosters)
        {
            LevelController = levelController;
            GameUI = gameUI;
            Loop = loop;
            _pool = pool;
            _popupsLoader = popupsLoader;
            CellInteraction = cellInteraction;
            Rounds = rounds;
            Boosters = boosters;
        }

        public void Dispose()
        {
            CellInteraction.Dispose();
            Loop.Clear();
            GameUI.Unbind();
            LevelController.Dispose();
            _pool.Dispose();
            _popupsLoader.ReleaseAll();
        }
    }
}