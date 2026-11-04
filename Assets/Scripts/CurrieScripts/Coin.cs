using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 10;

    void Reset() { // runs once, when the script is first added in the Editor
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PLAYER") {
            
            Debug.Log("Collected " + value + " POINTS");

            //Destroy(gameObject);
        }
    }
}
