using TowerDefence.Scripts.UI.Game.Popups;
using TowerDefence.Scripts.UI.Lobby;
using UnityEngine;

namespace TowerDefence.Scripts.Lobby
{
    public class LobbySceneContext : MonoBehaviour
    {
        [SerializeField] private LobbyWindow lobbyWindow;
        [SerializeField] private SettingsPopup settingsPopup;


        public LobbyWindow LobbyWindow => lobbyWindow;
        public SettingsPopup SettingsPopup => settingsPopup;
    }
}