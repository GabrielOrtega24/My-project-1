using UnityEngine;

namespace Juego3D
{
    /// <summary>
    /// Coin pickup. Notifies both the level (gateway unlock) and the game manager (score and victory).
    /// </summary>
    public class Coin : MonoBehaviour
    {
        private bool collected;

        private void OnTriggerEnter(Collider other)
        {
            if (collected || !other.CompareTag("Player"))
            {
                return;
            }

            collected = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoin();
            }

            if (LevelController.Instance != null)
            {
                LevelController.Instance.NotifyCoinCollected();
            }

            gameObject.SetActive(false);
        }
    }
}
