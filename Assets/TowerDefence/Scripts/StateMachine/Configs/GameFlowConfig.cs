using UnityEngine;

namespace TowerDefence.Scripts.StateMachine.Configs
{
    [CreateAssetMenu(fileName = "GameFlowConfig", menuName = "Configs/GameFlowConfig", order = 0)]
    public class GameFlowConfig : ScriptableObject
    {
        [SerializeField] private bool hasLobby;
        [Min(1)] [SerializeField] private int lobbyFromLevel = 1;
        [SerializeField] private bool openLobbyWhenUnlocked = true;
        [SerializeField] private bool returnToLobbyAfterLevel;

        public bool HasLobby => hasLobby;
        public int LobbyFromLevel => lobbyFromLevel;
        public bool OpenLobbyWhenUnlocked => openLobbyWhenUnlocked;
        public bool ReturnToLobbyAfterLevel => returnToLobbyAfterLevel;
    }
}