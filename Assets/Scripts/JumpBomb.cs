using UnityEngine;
using UnityEngine.UI;

public class JumpBomb : MonoBehaviour
{
    public float jumpBombForce = 30f;
    public float cooldown = 6f;

    public int smokeAmount = 15;
    public float smokeSpread = 1.5f;
    public float smokeSize = 0.4f;
    public Image cooldownImage;

    private Rigidbody rb;
    private float nextUseTime = 0f;
    private bool bombRequested = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Left mouse button
        if (Input.GetMouseButtonDown(0) && Time.time >= nextUseTime)
        {
            bombRequested = true;
            nextUseTime = Time.time + cooldown;
        }

        // Cooldown UI Update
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
        if (bombRequested)
        {
            UseJumpBomb();
            bombRequested = false;
        }
    }

    void UseJumpBomb()
    {
        // Remove existing vertical velocity so the launch is consistent
        rb.velocity = new Vector3(
            rb.velocity.x,
            0f,
            rb.velocity.z
        );

        // Launch PLAYER upward
        rb.AddForce(
            Vector3.up * jumpBombForce,
            ForceMode.Impulse
        );

        //SpawnSmoke();
    }

    void SpawnSmoke()
    {
        for (int i = 0; i < smokeAmount; i++)
        {
            GameObject smoke = GameObject.CreatePrimitive(
                PrimitiveType.Sphere
            );

            // Remove collider so smoke cannot affect PLAYER
            Destroy(smoke.GetComponent<Collider>());

            Vector3 offset = Random.insideUnitSphere * smokeSpread;
            offset.y *= 0.5f;

            smoke.transform.position =
                transform.position + offset;

            float randomSize = Random.Range(
                smokeSize * 0.5f,
                smokeSize * 1.5f
            );

            smoke.transform.localScale =
                Vector3.one * randomSize;

            Renderer renderer =
                smoke.GetComponent<Renderer>();

            renderer.material.color = Color.gray;

            // Smoke disappears after 1–2 seconds
            Destroy(smoke, Random.Range(1f, 2f));
        }
    }
}