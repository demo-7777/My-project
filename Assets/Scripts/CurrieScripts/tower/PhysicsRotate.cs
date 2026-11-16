using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PhysicsRotate : MonoBehaviour
{
    [SerializeField] private float speed = 90f; // deg/s
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // kinematic: we drive it, not forces
    }

    void FixedUpdate()
    {
        // Build the new rotation and apply it via the Rigidbody
        Quaternion delta = Quaternion.Euler(0f, speed*Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation*delta);
    }
}
