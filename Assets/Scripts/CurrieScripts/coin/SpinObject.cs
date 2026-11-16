using UnityEngine;

public class SpinObject : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 90f; // deg/s
    [SerializeField] private Vector3 axis = Vector3.up;

    void Update()
    {
        // Rotate around the chosen axis at a constant speed
        transform.Rotate(axis, spinSpeed * Time.deltaTime, Space.Self);        
    }
}
