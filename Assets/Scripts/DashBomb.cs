using UnityEngine;
using UnityEngine.UI;

public class DashBomb : MonoBehaviour
{
    public float dashForce = 20f;
    public float cooldown = 6f;
    public Image cooldownImage;

    private Rigidbody rb;
    private float nextUseTime = 0f;
    private bool dashRequested = false;

    private Vector3 dashDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1) && Time.time >= nextUseTime)
        {
            CalculateDashDirection();

            dashRequested = true;
            nextUseTime = Time.time + cooldown;
        }
        if (Time.time < nextUseTime)
        {
            cooldownImage.fillAmount =
                1f - ((nextUseTime - Time.time) / cooldown);
        }
        else
        {
            cooldownImage.fillAmount = 1f;
        }
    }

    void FixedUpdate()
    {
        if (dashRequested)
        {
            UseDashBomb();
            dashRequested = false;
        }
    }

    void CalculateDashDirection()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 inputDirection =
            (forward * z + right * x).normalized;

        if (inputDirection.magnitude > 0f)
        {
            dashDirection = inputDirection;
        }
        else
        {
            dashDirection = forward;
        }
    }

    void UseDashBomb()
    {
        Vector3 velocity = rb.velocity;

        rb.velocity = new Vector3(
            velocity.x,
            velocity.y,
            velocity.z
        );

        rb.AddForce(
            dashDirection * dashForce,
            ForceMode.Impulse
        );
    }
}