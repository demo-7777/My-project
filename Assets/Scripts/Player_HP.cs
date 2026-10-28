using UnityEngine;

public class Player_HP : MonoBehaviour
{
    private int player_current_HP;
    private int player_max_HP = 200;
    void Start()
    {
        player_current_HP = 200;
    }

    // Update is called once per frame
    void Update()
    {
        if (player_current_HP==0 && gameObject.name==PLAYER) { Destroy(gameObject); }
    }
}
