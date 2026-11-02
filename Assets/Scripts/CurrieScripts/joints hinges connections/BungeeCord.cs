using UnityEngine;

public class BungeeCord : MonoBehaviour
{
    [SerializeField] private Rigidbody anchorBody;
    [SerializeField] private float restLength = 3f;
    [SerializeField] private float stiffness  = 40f;
    [SerializeField] private float damping    = 2f;

    void Start()
    {
        SpringJoint sj = gameObject.AddComponent<SpringJoint>();
        sj.connectedBody = anchorBody;
        sj.spring = stiffness;
        sj.damper = damping;
        sj.minDistance = 0f;
        sj.maxDistance = restLength;
        sj.autoConfigureConnectedAnchor = false;
        sj.connectedAnchor = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
