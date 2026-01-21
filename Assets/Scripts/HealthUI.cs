using UnityEngine;
using TMPro; // <-- Nếu bạn dùng TextMeshPro

public class HealthUI : MonoBehaviour
{
    public PlayerHealth player;
    public TextMeshProUGUI healthText; // Đổi sang TMP nếu cần

    void Start()
    {
        player.OnHealthChanged += UpdateUI;
    }

    void UpdateUI(int newHealth)
    {
        healthText.text = "HP: " + newHealth;
    }
}
