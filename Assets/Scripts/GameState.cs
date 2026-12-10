namespace Juego3D
{
    /// <summary>
    /// Game-wide progress: coins collected across every scenario plus the victory flag.
    /// Free of Unity lifecycle on purpose so it can be verified deterministically.
    /// </summary>
    public class GameState
    {
        public GameState(int totalCoins)
        {
            TotalCoins = totalCoins < 0 ? 0 : totalCoins;
        }

        public int TotalCoins { get; }

        public int CollectedCoins { get; private set; }

        public bool IsGameOver { get; private set; }

        /// <summary>Registers one collected coin. Returns true when that coin completed the game.</summary>
        public bool AddCoin()
        {
            if (IsGameOver || TotalCoins == 0)
            {
                return false;
            }

            CollectedCoins++;

            if (CollectedCoins < TotalCoins)
            {
                return false;
            }

            IsGameOver = true;
            return true;
        }
    }
}
