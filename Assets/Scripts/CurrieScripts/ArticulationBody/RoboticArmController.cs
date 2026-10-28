using UnityEngine;

public class RoboticArmController : MonoBehaviour
{
    public ArticulationBody joint1;
    public ArticulationBody joint2;
    public ArticulationBody joint3;

    // Update is called once per frame
    void Update()
    {
        SetTargetPosition(joint1, Mathf.Sin(Time.time)*45);
        SetTargetPosition(joint2, Mathf.Cos(Time.time)*30);
        SetTargetPosition(joint3, Mathf.Sin(Time.time)*15);
    }

    void SetTargetPosition(ArticulationBody joint, float targetAngle) {
        var drive = joint.xDrive;
        drive.target = targetAngle;
        joint.xDrive = drive;
    }
}
