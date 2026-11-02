using UnityEngine;

[RequireComponent(typeof(HingeJoint))]
public class SpinningWheel : MonoBehaviour
{
    [SerializeField] private float targetRPM = 300f;
    [SerializeField] private float motorForce = 100f;

    void Start()
    {
        HingeJoint hinge = GetComponent<HingeJoint>();
        hinge.useMotor = true;

        JointMotor motor     = hinge.motor;
        motor.targetVelocity = targetRPM * 6f; // RPM -> deg/s
        motor.force          = motorForce;
        motor.freeSpin       = false;
        hinge.motor          = motor;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
