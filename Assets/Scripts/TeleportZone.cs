using UnityEngine;

/*
Create an empty GameObject and use a Box Collider as the invisible trigger volume:
1. Hierarchy → Create Empty
2. Rename it something like TeleportZone
3. Add a Box Collider
4. Check Is Trigger
5. Resize the Box Collider so it forms a wide, flat zone
6. Do not add a Mesh Renderer, so it stays invisible
7. Attach this script:

Then set Teleport Position in the Inspector.

This gives you an invisible rectangular zone that teleports PLAYER as soon as the player enters it. 
For a kill floor, make the Box Collider wide and thin underneath the playable area.
*/

public class TeleportZone : MonoBehaviour
{
    public Vector3 teleportPosition;
    public Vector3 teleportRotation;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "PLAYER")
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            other.transform.position = teleportPosition;
            other.transform.eulerAngles = teleportRotation;

            if (rb != null)
            {
                rb.velocity = Vector3.zero;
            }
        }
    }
}