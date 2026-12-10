using UnityEngine;

namespace Juego3D
{
    /// <summary>
    /// Physics based movement from the class guide, with a horizontal speed clamp so the
    /// sphere stays controllable while it navigates the obstacles.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float acceleration = 10f;

        [SerializeField] private float maxSpeed = 8f;

        [SerializeField] private float braking = 6f;

        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            Vector3 direction = new Vector3(horizontal, 0f, vertical);

            body.AddForce(direction * acceleration, ForceMode.Force);

            Vector3 velocity = body.linearVelocity;
            Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

            if (direction.sqrMagnitude < 0.01f)
            {
                // Bleed off speed when the player releases the keys so the level stays fluid.
                float damp = Mathf.Clamp01(1f - braking * Time.fixedDeltaTime);
                body.linearVelocity = new Vector3(horizontalVelocity.x * damp, velocity.y, horizontalVelocity.z * damp);
                return;
            }

            if (horizontalVelocity.magnitude > maxSpeed)
            {
                Vector3 clamped = horizontalVelocity.normalized * maxSpeed;
                body.linearVelocity = new Vector3(clamped.x, velocity.y, clamped.z);
            }
        }
    }
}
