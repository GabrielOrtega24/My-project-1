using System;
using UnityEngine;

namespace Juego3D
{
    /// <summary>
    /// Persistent state shared by both scenarios: score and elapsed time survive scene loads.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private int totalCoins = 10;

        private GameState state;

        public int TotalCoins => state?.TotalCoins ?? totalCoins;

        public int CollectedCoins => state?.CollectedCoins ?? 0;

        public float ElapsedTime { get; private set; }

        public bool IsGameOver => state != null && state.IsGameOver;

        public event Action CoinsChanged;

        public event Action GameEnded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            state = new GameState(totalCoins);

            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (IsGameOver)
            {
                return;
            }

            ElapsedTime += Time.deltaTime;
        }

        public void AddCoin()
        {
            if (state == null)
            {
                return;
            }

            bool gameEnded = state.AddCoin();
            CoinsChanged?.Invoke();

            if (gameEnded)
            {
                GameEnded?.Invoke();
            }
        }
    }
}
