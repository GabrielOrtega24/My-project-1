using UnityEngine;

namespace Juego3D
{
    /// <summary>
    /// Keeps the camera at a fixed offset from the player, preserving framing across scenarios.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;

        [SerializeField] private Vector3 offset = new Vector3(0f, 9.5f, -10f);

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");

                if (player == null)
                {
                    return;
                }

                target = player.transform;
            }

            transform.position = target.position + offset;
        }
    }
}
