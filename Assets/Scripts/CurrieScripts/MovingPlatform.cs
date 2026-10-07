using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 travel = new Vector3(4f, 0f, 0f); // meters
    [SerializeField] private float period = 4f;                        // seconds per cycle

    private Rigidbody rb;
    private Vector3 start;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        start = rb.position;
    }

    
    void FixedUpdate()
    {
        float s = Mathf.Sin(2f*Mathf.PI*Time.time/period);
        rb.MovePosition(start + 0.5f * travel * s);
    }
}
