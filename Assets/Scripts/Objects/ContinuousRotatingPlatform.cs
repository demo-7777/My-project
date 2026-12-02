using UnityEngine;

public class ContinuousRotatingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;
    [SerializeField] private float rotationSpeed = 45f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Quaternion deltaRotation =
            Quaternion.AngleAxis(rotationSpeed * Time.fixedDeltaTime, rotationAxis.normalized);

        rb.MoveRotation(rb.rotation * deltaRotation);
    }
}