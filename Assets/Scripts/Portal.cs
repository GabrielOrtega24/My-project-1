using UnityEngine;
using UnityEngine.SceneManagement;

namespace Juego3D
{
    /// <summary>
    /// Gateway between scenarios. Stays locked until every coin of the current scenario is collected.
    /// </summary>
    public class Portal : MonoBehaviour
    {
        [SerializeField] private string nextSceneName = "Escenario2";

        private bool transitioning;

        public void SetNextScene(string sceneName)
        {
            nextSceneName = sceneName;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (transitioning || !other.CompareTag("Player"))
            {
                return;
            }

            LevelController level = LevelController.Instance;

            if (level == null || !level.IsCleared)
            {
                int missing = level != null ? level.RemainingCoins : 0;
                HudController hud = FindAnyObjectByType<HudController>();

                if (hud != null)
                {
                    hud.ShowPortalHint($"El portal esta bloqueado. Faltan {missing} monedas.");
                }

                return;
            }

            transitioning = true;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
