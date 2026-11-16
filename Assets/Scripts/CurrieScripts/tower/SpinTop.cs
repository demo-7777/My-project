using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SpinTop : MonoBehaviour
{
    [SerializeField] private float torqueStrength = 10f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Apply torque upward to spin around Y axis
        rb.AddTorque(Vector3.up*torqueStrength, ForceMode.Force);
    }
}
