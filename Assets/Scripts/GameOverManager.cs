using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    public PlayerHealth player;

    void Start()
    {
        player.OnHealthChanged += CheckGameOver;
    }

    void CheckGameOver(int hp)
    {
        if (hp <= 0)
        {
            Debug.Log("GAME OVER!");
        }
    }
}
