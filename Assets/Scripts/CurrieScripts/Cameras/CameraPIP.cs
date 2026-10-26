using UnityEngine;

public class CameraPIP : MonoBehaviour
{
    public Camera secondaryCamera; // ref to the second camera
    void Start()
    {
        secondaryCamera.rect = new Rect(0.75f, 0.75f, 0.2f, 0.2f);
    }
}
