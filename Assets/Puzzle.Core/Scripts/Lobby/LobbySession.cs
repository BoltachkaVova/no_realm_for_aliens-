using System;
using Puzzle.Core.Scripts.UI.Lobby;

namespace Puzzle.Core.Scripts.Lobby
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