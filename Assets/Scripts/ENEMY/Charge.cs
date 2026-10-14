using UnityEngine;

public class Charge : MonoBehaviour
{
    [SerializeField] private float hardImpactSpeed = 30f;

    void OnCollisionEnter(Collision collision) {
        float impactSpeed = collision.relativeVelocity.magnitude; // m/s
        Vector3 point = collision.GetContact(0).point;

        if (impactSpeed>hardImpactSpeed) {
            // transform.position = new Vector3(27.46f, 1f, -13.77f); kill and respawn

            Rigidbody rb = GetComponent<Rigidbody>();
            rb.AddForce(new Vector3(0f, 9f, 0f), ForceMode.Impulse);

            Debug.Log("Hard hit by " + collision.gameObject.name + " at " + point + ", " + impactSpeed.ToString("F1") + " m/s");
        }
    }
}
