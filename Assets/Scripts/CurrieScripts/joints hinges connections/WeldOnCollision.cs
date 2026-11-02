using UnityEngine;

public class WeldOnCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision col) {
        // Weld this object to whatever it hits
        FixedJoint joint = gameObject.AddComponent<FixedJoint>();
        joint.connectedBody = col.rigidbody;
        joint.breakForce = 500f;              // newtons
        joint.breakTorque = 200f;             // newton meters
    }
}
