using UnityEngine;

public class SphereSpawner : MonoBehaviour
{
    public Vector3 spawnPosition = new Vector3(0,1,0);
    public float spawnRadius = 5f;
    public float sphereLifetime = 5f;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) {
            SpawnSphere();
        }
    }

    void SpawnSphere() {
        // 1. create primitive sphere
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        // 2. Choose random horizontal position near spawnPosition
        Vector3 randomOffset = Random.insideUnitSphere * spawnRadius;
        randomOffset.y = 0; // keep spheres at same height
        sphere.transform.position = transform.position + randomOffset;

        // 3. Add rigidbody so pheres fall under gravity
        sphere.AddComponent<Rigidbody>();

        // 4. Assign random color
        Renderer sphereRenderer = sphere.GetComponent<Renderer>();
        sphereRenderer.material.color = GetRandomColor();

        // 5. Schedule automatic destruction
        Destroy(sphere, sphereLifetime);
    }

    // Return random color with rbg values
    Color GetRandomColor() { return new Color(Random.value,Random.value,Random.value); }
}
