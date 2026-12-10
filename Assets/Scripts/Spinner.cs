using UnityEngine;

namespace Juego3D
{
    /// <summary>Continuous rotation for the coins, as required by the collectible mechanic.</summary>
    public class Spinner : MonoBehaviour
    {
        [SerializeField] private Vector3 degreesPerSecond = new Vector3(0f, 120f, 0f);

        private void Update()
        {
            transform.Rotate(degreesPerSecond * Time.deltaTime, Space.World);
        }
    }
}
