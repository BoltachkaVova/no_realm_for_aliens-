using System;

namespace TowerDefence.Scripts.Data.App
{
    [Serializable]
    public class RewardsData
    {
        public int Coins;
        public int Currency;

        public RewardsData()
        {
            Coins = 0;
            Currency = 0;
        }

        public RewardsData(int coins, int currency)
        {
            Coins = coins;
            Currency = currency;
        }
    }
}