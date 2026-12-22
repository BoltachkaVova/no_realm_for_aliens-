using Puzzle.Core.Scripts.UI.Game.Popups;
using Puzzle.Core.Scripts.UI.Lobby;
using UnityEngine;

namespace Puzzle.Core.Scripts.Lobby
{
    public class LobbySceneContext : MonoBehaviour
    {
        [SerializeField] private LobbyWindow lobbyWindow;
        [SerializeField] private SettingsPopup settingsPopup;


        public LobbyWindow LobbyWindow => lobbyWindow;
        public SettingsPopup SettingsPopup => settingsPopup;
    }
}