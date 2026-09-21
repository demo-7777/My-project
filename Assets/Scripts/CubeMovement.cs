using UnityEngine;

public class CubeMovement : MonoBehaviour
{
    public float moveForce = 10f;
    public float jumpForce = 6f;

    private Rigidbody rb;

    public float groundCheckDistance = 0.6f;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }


    void Update() {
        isGrounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            groundCheckDistance
            );

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction = (forward * z + right * x).normalized;

        rb.AddForce(direction * moveForce, ForceMode.Acceleration);

        
    }
}