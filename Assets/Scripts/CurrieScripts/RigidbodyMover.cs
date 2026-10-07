using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RigidbodyMover : MonoBehaviour
{
    
    [SerializeField] private float acceleration = 20f; // m/s^2
    private Rigidbody rb;
    private Vector3 moveInput;

    void Start()
    {
        moveInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized;
    }

    
    void FixedUpdate()
    {
        rb.AddForce(moveInput*acceleration, ForceMode.Acceleration);
    }
}
