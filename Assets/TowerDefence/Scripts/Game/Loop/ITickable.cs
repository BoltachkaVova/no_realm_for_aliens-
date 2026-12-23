namespace TowerDefence.Scripts.Game.Loop
{
    public interface ITickable
    {
        public void Tick(float deltaTime);
    }

    public interface ILateTickable
    {
        public void LateTick(float deltaTime);
    }
}
