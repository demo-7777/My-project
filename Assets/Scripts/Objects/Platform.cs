using UnityEngine;

public class Platform : MonoBehaviour
{
    public Vector3 movementOffset = new Vector3(10f, 0f, 0f);
    public float speed = 2f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Vector3 endPosition;

    private Rigidbody playerRb;
    private Vector3 previousPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        startPosition = transform.position;
        endPosition = startPosition + movementOffset;

        previousPosition = rb.position;
    }

    void FixedUpdate()
    {
        float distance = Vector3.Distance(startPosition, endPosition);

        float t = Mathf.PingPong(
            Time.time * speed / distance,
            1f
        );

        Vector3 targetPosition =
            Vector3.Lerp(startPosition, endPosition, t);

        Vector3 platformMovement =
            targetPosition - rb.position;

        rb.MovePosition(targetPosition);

        // Carry PLAYER with the platform
        if (playerRb != null)
        {
            playerRb.MovePosition(
                playerRb.position + platformMovement
            );
        }

        previousPosition = targetPosition;
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.name != "PLAYER")
            return;

        foreach (ContactPoint contact in collision.contacts)
        {
            // PLAYER is standing on top of the platform
            if (contact.point.y > transform.position.y)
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