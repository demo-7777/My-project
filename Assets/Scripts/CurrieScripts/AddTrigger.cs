using UnityEngine;
using UnityEngine.SceneManagement;

public class AddTrigger : MonoBehaviour
{
    private SphereCollider sphereCol;

    public Vector3 teleportPosition;
    public Vector3 teleportRotation;

    void Start()
    {
        sphereCol = gameObject.AddComponent<SphereCollider>();
        sphereCol.radius = 0f; // meters
        sphereCol.isTrigger = true;
    }

    /*
    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PLAYER") {
            Debug.Log(other.gameObject.name + " has entered trigger zone.");
            Destroy(gameObject);
            other.transform.position = teleportPosition;
            other.transform.eulerAngles = teleportRotation;
        }
    }
    */
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "PLAYER")
        {
            Debug.Log(other.gameObject.name + " has entered trigger zone.");

            SceneManager.LoadScene("Hub World");
        }
    }

}
