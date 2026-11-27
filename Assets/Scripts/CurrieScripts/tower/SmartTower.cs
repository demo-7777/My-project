using UnityEngine;

public class SmartTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform barrelPivot; // child: pitches
        // up/down
    
    [Header("Rotation")]
    [SerializeField] private float yawSpeed = 90f;  // deg/s
    [SerializeField] private float pitchSpeed = 60f; // deg/s vertical
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 45f; // child: pitches

    [Header("Firing")]
    [SerializeField] private float fireRate = 1f; // fire rate
    private float nextFireTIme = 0f;

    void Update() {
        if (target==null) return;

        // Yaw: rotate base horizontally toward target

        Vector3 flatDirection = target.position - transform.position;
        flatDirection.y = 0f; // keep level, no tilting the base

        if (flatDirection != Vector3.zero) {
            Quaternion desiredYaw = Quaternion.LookRotation(flatDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredYaw,
                yawSpeed*Time.deltaTime/90f // normalize speed
            );

        }

        if (barrelPivot != null) {
            Vector3 localDir = barrelPivot.InverseTransformPoint(target.position);
            float desiredPitch = -Mathf.Atan2(localDir.y, localDir.z)*Mathf.Rad2Deg;
            desiredPitch = Mathf.Clamp(desiredPitch, minPitch, maxPitch);

            float currentPitch = barrelPivot.localEulerAngles.x;
            // Convert from unity's 0-360 range to -180..180
            if (currentPitch>180f) currentPitch -= 360f;

            float newPitch = Mathf.MoveTowardsAngle(currentPitch, desiredPitch, pitchSpeed*Time.deltaTime);
            // TODO: finish rest of script
        }
    }

}
