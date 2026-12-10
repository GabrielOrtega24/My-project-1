using System;
using UnityEngine;

namespace Juego3D
{
    /// <summary>
    /// Tracks the coins of one scenario and removes the access barrier once the scenario is complete.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class LevelController : MonoBehaviour
    {
        public static LevelController Instance { get; private set; }

        [SerializeField] private int totalCoins;

        [SerializeField] private GameObject accessBarrier;

        private LevelProgress progress;

        public int TotalCoins => progress?.TotalCoins ?? 0;

        public int RemainingCoins => progress?.RemainingCoins ?? 0;

        public bool IsCleared => progress != null && progress.IsCleared;

        public event Action Cleared;

        private void Awake()
        {
            Instance = this;

            if (totalCoins <= 0)
            {
                totalCoins = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
            }

            progress = new LevelProgress(totalCoins);
        }

        private void Start()
        {
            if (IsCleared)
            {
                OpenAccess();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void SetAccessBarrier(GameObject barrier)
        {
            accessBarrier = barrier;
        }

        public void NotifyCoinCollected()
        {
            if (progress == null)
            {
                return;
            }

            if (progress.CollectCoin())
            {
                OpenAccess();
            }
        }

        private void OpenAccess()
        {
            if (accessBarrier != null)
            {
                accessBarrier.SetActive(false);
            }

            Cleared?.Invoke();
        }
    }
}
