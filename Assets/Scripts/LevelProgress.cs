namespace Juego3D
{
    /// <summary>
    /// Progress of a single scenario. The gateway unlocks once every coin of the scenario is collected.
    /// </summary>
    public class LevelProgress
    {
        public LevelProgress(int totalCoins)
        {
            TotalCoins = totalCoins < 0 ? 0 : totalCoins;
            RemainingCoins = TotalCoins;
        }

        public int TotalCoins { get; }

        public int RemainingCoins { get; private set; }

        public bool IsCleared => RemainingCoins == 0;

        /// <summary>Registers one collected coin. Returns true when that coin cleared the scenario.</summary>
        public bool CollectCoin()
        {
            if (IsCleared)
            {
                return false;
            }

            RemainingCoins--;
            return IsCleared;
        }
    }
}
