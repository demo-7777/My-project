using UnityEngine;

[RequireComponent(typeof(HingeJoint))]
public class Door : MonoBehaviour
{
    [SerializeField] private float openAngle  = -90f;
    [SerializeField] private float closeAngle = 0;
    [SerializeField] private float speed      = 120f; // deg/s


    private HingeJoint _hinge;
    private bool _open = false;

    // Update is called once per frame
    private void Awake()
    {
        _hinge = GetComponent<HingeJoint>();
        _hinge.useMotor  = false;
        _hinge.useLimits = true;
        JointLimits lim = _hinge.limits;
        lim.min = -90f;
        lim.max = 0f;
        _hinge.limits = lim;
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.E)) ToggleDoor();
    }

    private void ToggleDoor() {
        _open = !_open;

        JointSpring spring = _hinge.spring;
        spring.targetPosition = _open ? openAngle : closeAngle;
        spring.spring = 50f;
        spring.damper = 5f;
        _hinge.spring = spring;
        _hinge.useSpring = true;
    }
}
