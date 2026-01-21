using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public event Action<int> OnHealthChanged;

    private bool isDead = false;   // ← thêm dòng này

    public void TakeDamage(int dmg)
    {
        if (isDead) return;   // ← nếu đã chết thì không trừ máu nữa

        health -= dmg;

        if (health <= 0)      // ← khóa không cho âm máu
        {
            health = 0;
            isDead = true;
        }

        OnHealthChanged?.Invoke(health);
    }
}
