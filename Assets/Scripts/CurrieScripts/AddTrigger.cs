using UnityEngine;

public class AddTrigger : MonoBehaviour
{
    private SphereCollider sphereCol;

    void Start()
    {
        sphereCol = gameObject.AddComponent<SphereCollider>();
        sphereCol.radius = 0f; // meters
        sphereCol.isTrigger = true;
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PLAYER") {
            Debug.Log(other.gameObject.name + " has entered trigger zone.");
            Destroy(gameObject);
        }
    }

}
