namespace TowerDefence.Scripts.StateMachine.Flows
{
    public interface IGameFlow
    {
        public bool IsLobbyAvailable { get; }
        public void AfterBoot();
        public void PlayPressed();
        public void HomePressed();
    }
}