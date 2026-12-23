using System;
using TowerDefence.Scripts.UI.Lobby;

namespace TowerDefence.Scripts.Lobby
{
    public class LobbySession : IDisposable
    {
        public LobbyUI LobbyUI { get; }

        public LobbySession(LobbyUI lobbyUI)
        {
            LobbyUI = lobbyUI;
        }
        public void Dispose()
        {
            LobbyUI.Unbind();
        }
    }
}