using UnityEngine;

public class DynamicCameraTracking : MonoBehaviour
{
    public Transform[] targets;        // array of GameObjects to track
    private int currentTargetIndex = 0; // start by tracking the first object
    public Vector3 offset;
    public float smoothSpeed = 0.125f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) {
            currentTargetIndex = (currentTargetIndex + 1) % targets.Length; // cycle through targets
        } // Switch target when 'E' is pressed
    }

    void LateUpdate() {
        Vector3 desiredPosition = targets[currentTargetIndex].position + offset; // follow current target
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
