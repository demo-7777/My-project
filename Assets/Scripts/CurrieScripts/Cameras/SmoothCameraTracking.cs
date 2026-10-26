using UnityEngine;

public class SmoothCameraTracking : MonoBehaviour
{
    public Transform target;           // the GameObject the camera will follow
    public float smoothSpeed = 0.125f; // speed of the camera's movement
    public Vector3 offset;             // Offset from the target's position
    
    void LateUpdate() {
        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
