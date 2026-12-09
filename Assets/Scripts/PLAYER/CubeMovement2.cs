using UnityEngine;

public class CubeMovement2 : MonoBehaviour
{
    public float acceleration = 100f;
    public float jumpForce = 6f;

    private Rigidbody rb;

    private bool isGrounded;
    public float groundStickForce = 20f;

    public float crouchMoveMultiplier = 0.4f;
    public bool isCrouching;
    public Renderer cubeRenderer;
    private Color normalColor;

    public float maxSpeed = 8f;

    public float groundGraceTime = 0.1f;
    private float lastGroundedTime = -1f;


    void Start()
    {
        rb = GetComponent<Rigidbody>();

        cubeRenderer = GetComponent<Renderer>();
        normalColor = cubeRenderer.material.color;
    }


    void Update()
    {
        /*
        Vector3 groundCheckPosition =
        transform.position + Vector3.down * groundCheckOffset;
        isGrounded = Physics.CheckSphere(
            groundCheckPosition,
            groundCheckRadius  
        );
        */
        //isGrounded = CheckGrounded();

        isCrouching = Input.GetKey(KeyCode.LeftShift);

        if (isCrouching)
        {
            cubeRenderer.material.color = Color.red;
        }
        else
        {
            cubeRenderer.material.color = normalColor;
        }

        if (
            Input.GetKeyDown(KeyCode.Space) &&
            Time.time - lastGroundedTime <= groundGraceTime
        )
        {
            isGrounded = false;
            lastGroundedTime = -1f;

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            Debug.Log("Jump Allowed");

            if (FlipPanelManager.Instance != null)
            {
                FlipPanelManager.Instance.FlipAll();
            }
        }

        //Debug.Log(rb.velocity);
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
        Vector3 targetVelocity = direction * maxSpeed;

        if (isCrouching)
        {
            targetVelocity *= crouchMoveMultiplier;
        }

        Vector3 currentVelocity = rb.velocity;
        Vector3 horizontalVelocity = new Vector3(
            currentVelocity.x,
            0f,
            currentVelocity.z
        );

        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );

        rb.velocity = new Vector3(
            horizontalVelocity.x,
            currentVelocity.y,
            horizontalVelocity.z
        );


    }

    void OnCollisionStay(Collision collision)
    {
        isGrounded = false;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) > 0.7f)
            {
                isGrounded = true;
                lastGroundedTime = Time.time;
                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

}