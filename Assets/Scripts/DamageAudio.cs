using UnityEngine;

public class DamageAudio : MonoBehaviour
{
    public PlayerHealth player;
    public AudioSource audioSource;

    void Start()
    {
        player.OnHealthChanged += PlayHitSound;
    }

    void PlayHitSound(int hp)
    {
        audioSource.Play();
    }
}
