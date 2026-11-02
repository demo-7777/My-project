using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    [SerializeField] private Rigidbody frame;
    [SerializeField] private float slideDistance = 2f;

    private void Start()
    {
        ConfigurableJoint cj = gameObject.AddComponent<ConfigurableJoint>();

        // Lock everything except Z translation
        cj.xMotion = ConfigurableJointMotion.Locked;
        cj.yMotion = ConfigurableJointMotion.Locked;
        cj.zMotion = ConfigurableJointMotion.Limited;
        cj.angularXMotion = ConfigurableJointMotion.Locked;
        cj.angularYMotion = ConfigurableJointMotion.Locked;
        cj.angularZMotion = ConfigurableJointMotion.Locked;

        SoftJointLimit limit = new SoftJointLimit();
        limit.limit = slideDistance;
        cj.linearLimit = limit;
    }

}
