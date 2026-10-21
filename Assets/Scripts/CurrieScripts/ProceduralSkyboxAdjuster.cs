using UnityEngine;

public class ProceduralSkyboxAdjuster : MonoBehaviour
{
    public Material proceduralSkybox;

    void Start()
    {
        RenderSettings.skybox = proceduralSkybox;
    }

    void Update() {
        float timeOfDay = Mathf.PingPong(Time.time, 24);
        proceduralSkybox.SetFloat("_SunSize", Mathf.Lerp(0.1f, 1.0f, timeOfDay/24));
        proceduralSkybox.SetFloat("_AtmosphereTHickness", Mathf.Lerp(0.5f, 1.5f, timeOfDay/24));
    }

}
