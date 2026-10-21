using UnityEngine;

public class CustomSkyboxLoader : MonoBehaviour
{
    public Material customSkybox;

    void Start()
    {
        RenderSettings.skybox = customSkybox;
    }

}
