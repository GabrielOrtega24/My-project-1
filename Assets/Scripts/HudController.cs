using TMPro;
using UnityEngine;

namespace Juego3D
{
    /// <summary>
    /// Single HUD used by both scenarios: coin counter, timer, gateway hint and victory panel.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    public class HudController : MonoBehaviour
    {
        [SerializeField] private TMP_Text coinsLabel;

        [SerializeField] private TMP_Text timeLabel;

        [SerializeField] private GameObject victoryPanel;

        [SerializeField] private TMP_Text victoryLabel;

        [SerializeField] private TMP_Text portalHintLabel;

        private GameManager game;

        /// <summary>Formats elapsed seconds as mm:ss for the on screen timer.</summary>
        public static string FormatTime(float seconds)
        {
            if (seconds < 0f)
            {
                seconds = 0f;
            }

            int totalSeconds = Mathf.FloorToInt(seconds);
            return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
        }

        public void Bind(TMP_Text coins, TMP_Text time, GameObject victory, TMP_Text victoryText, TMP_Text hint)
        {
            coinsLabel = coins;
            timeLabel = time;
            victoryPanel = victory;
            victoryLabel = victoryText;
            portalHintLabel = hint;
        }

        private void Awake()
        {
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(false);
            }

            if (portalHintLabel != null)
            {
                portalHintLabel.gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            game = GameManager.Instance;

            if (game == null)
            {
                return;
            }

            game.CoinsChanged += RefreshCoins;
            game.GameEnded += ShowVictory;
            RefreshCoins();

            if (game.IsGameOver)
            {
                ShowVictory();
            }
        }

        private void OnDisable()
        {
            if (game == null)
            {
                return;
            }

            game.CoinsChanged -= RefreshCoins;
            game.GameEnded -= ShowVictory;
        }

        private void Update()
        {
            if (game == null || timeLabel == null)
            {
                return;
            }

            timeLabel.text = "Tiempo: " + FormatTime(game.ElapsedTime);
        }

        public void ShowPortalHint(string message)
        {
            if (portalHintLabel == null)
            {
                return;
            }

            portalHintLabel.text = message;
            portalHintLabel.gameObject.SetActive(true);
            CancelInvoke(nameof(HidePortalHint));
            Invoke(nameof(HidePortalHint), 3f);
        }

        private void HidePortalHint()
        {
            if (portalHintLabel != null)
            {
                portalHintLabel.gameObject.SetActive(false);
            }
        }

        private void RefreshCoins()
        {
            if (game == null || coinsLabel == null)
            {
                return;
            }

            coinsLabel.text = $"Monedas: {game.CollectedCoins}/{game.TotalCoins}";
        }

        private void ShowVictory()
        {
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }

            if (portalHintLabel != null)
            {
                portalHintLabel.gameObject.SetActive(false);
            }

            if (victoryLabel != null)
            {
                victoryLabel.text = $"¡Ganaste! Monedas recolectadas: {game.CollectedCoins}";
            }
        }
    }
}
