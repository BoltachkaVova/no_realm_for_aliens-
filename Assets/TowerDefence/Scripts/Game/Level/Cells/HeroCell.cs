using TowerDefence.Scripts.Game.Level.Base;
using TowerDefence.Scripts.Game.Level.Statues;

namespace TowerDefence.Scripts.Game.Level.Cells
{
    public class HeroCell : BaseCell
    {
        public bool IsBlocked { get; private set; }
        public bool IsFree => !IsBlocked && Statue == null;
        public int BreakPrice { get; private set; }
        
        public Obstacles.Obstacle Obstacle { get; private set; }
        public Statue Statue { get; private set; }
        
        public float EnergyPerSecond { get; private set; }
        
        public void ResetEnergy() => EnergyPerSecond = 0f;
        public void AddEnergy(float value) => EnergyPerSecond += value;

        public void SetStatue(Statue statue) => Statue = statue;
        
        public void Block(int breakPrice, Obstacles.Obstacle obstacle)
        {
            IsBlocked = true;
            BreakPrice = breakPrice;
            Obstacle = obstacle;
        }

        public void Unblock()
        {
            IsBlocked = false;
            BreakPrice = 0;
            Obstacle = null;
        }

        public override void ReturnToPool()
        {
            Statue = null;
            
            Unblock();
            ResetEnergy();
            base.ReturnToPool();
        }
    }
}
