using UnityEngine;

public class CubeRenderer : MonoBehaviour
{
    public GameObject cube;

    void Start()
    {
        // Instantiate a cube in the scene
        cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.position = new Vector3(52,3,-90);
        cube.GetComponent<Renderer>().material = new Material(Shader.Find("Standard"));
    }
}
