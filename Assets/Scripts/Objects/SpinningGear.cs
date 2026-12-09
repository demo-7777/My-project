using UnityEngine;

public class SpinningGear : MonoBehaviour
{
    public Vector3 rotationAxis = Vector3.right;
    public float rotationSpeed = 45f;

    private Rigidbody rb;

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
    }
}