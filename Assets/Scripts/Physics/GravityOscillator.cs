using UnityEngine;

public class GravityOscillator : MonoBehaviour
{
    void Start()
    {
        // Call MyAction after 0 seconds delay, then every 5 seconds
        InvokeRepeating(nameof(MyAction), 0f, 5f);
    }

    void MyAction()
    {
        Debug.Log("Action triggered every 5 seconds!");
        if (Physics.gravity == new Vector3(0f, 9.8f, 0f)) {
            Physics.gravity = new Vector3(0f, -9.8f, 0f);
        }
        else {Physics.gravity = new Vector3(0f, 9.8f, 0f);}
    }
}
