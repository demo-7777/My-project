using UnityEngine;

public class TowerAim : MonoBehaviour
{
    [SerializeField] private Transform player;

    void Update()
    {
        if (player==null) return;

        // Snap to aim at PLAYER instantly
        transform.LookAt(player);

        // Optional: keep level (don't tilt up/down)
        // Vector3 flat = new Vector3(player.position.x,
        //                            transform.position.y,
        //                            player.position.z);
        // transform.Lookat(flat);
    }
}
