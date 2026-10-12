using UnityEngine;

public class ChaseTarget : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;

    void Update()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction*speed*Time.deltaTime;
    }
}
