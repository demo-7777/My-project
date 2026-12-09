using UnityEngine;

public class SpinningPlatform : MonoBehaviour
{
    public Vector3 rotationAxis = Vector3.up;
    public float rotationSpeed = 45f;

    public bool rotatePlayerCamera = true;

    private Rigidbody rb;
    private Rigidbody playerRb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Quaternion deltaRotation =
            Quaternion.AngleAxis(
                rotationSpeed * Time.fixedDeltaTime,
                rotationAxis.normalized
            );

        rb.MoveRotation(rb.rotation * deltaRotation);

        if (playerRb != null)
        {
            Vector3 offset = playerRb.position - rb.position;
            Vector3 rotatedOffset = deltaRotation * offset;

            Vector3 newPlayerPosition =
                rb.position + rotatedOffset;

            playerRb.MovePosition(newPlayerPosition);

            if (rotatePlayerCamera)
            {
                Quaternion playerDeltaRotation =
                    Quaternion.AngleAxis(
                        rotationSpeed * 1.08f * Time.fixedDeltaTime,
                        rotationAxis.normalized
                    );

                playerRb.MoveRotation(
                    playerDeltaRotation * playerRb.rotation
                );
            }
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.name != "PLAYER")
            return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.down) > 0.5f)
            {
                playerRb = collision.rigidbody;
                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.name == "PLAYER")
        {
            playerRb = null;
        }
    }
}