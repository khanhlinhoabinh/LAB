using UnityEngine;

public class DamageTest : MonoBehaviour
{
    public PlayerHealth player;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            player.TakeDamage(10);
        }
    }
}
