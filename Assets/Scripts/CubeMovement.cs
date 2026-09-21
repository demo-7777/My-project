using UnityEngine;

public class CubeMovement : MonoBehaviour
{
    public float moveForce = 10f;
    public float jumpForce = 6f;

    private Rigidbody rb;

    public float groundCheckDistance = 0.6f;
    private bool isGrounded;

    public float crouchMoveMultiplier = 0.4f;
    public bool isCrouching;
    public Renderer cubeRenderer;
    private Color normalColor;

    public float maxSpeed = 8f;


    void Start()
    {
        rb = GetComponent<Rigidbody>();

        cubeRenderer = GetComponent<Renderer>();
        normalColor = cubeRenderer.material.color;
    }


    void Update() {
        isGrounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            groundCheckDistance
            );

        isCrouching = Input.GetKey(KeyCode.LeftShift);

        if (isCrouching) 
        {
            cubeRenderer.material.color = Color.red;
        }
        else
        {
            cubeRenderer.material.color = normalColor;
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        Debug.Log(rb.velocity);
    }

    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        float currentMoveForce = moveForce;

        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction = (forward * z + right * x).normalized;

        if (isCrouching)
        {
            currentMoveForce *= crouchMoveMultiplier;
        }

        rb.AddForce(direction * currentMoveForce, ForceMode.Acceleration);

        
    }
}