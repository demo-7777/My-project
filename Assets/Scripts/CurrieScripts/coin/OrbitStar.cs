using UnityEngine;

public class OrbitStar : MonoBehaviour
{
    [SerializeField] private Transform star;                  // drag the star here
    [SerializeField] private float orbitSpeed = 45f;          // degrees per second
    [SerializeField] private Vector3 orbitAxis = Vector3.up;  

    void Update()
    {
        if (star==null) return;

        // rotate this object around the star's position
        transform.RotateAround(
            star.position, 
            orbitAxis, 
            //targetRotation, 
            orbitSpeed*Time.deltaTime
        );
    }
}
