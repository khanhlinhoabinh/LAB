using UnityEngine;
using UnityEngine.Events;

public class UnityEventDemo : MonoBehaviour
{
    public UnityEvent OnDamageTaken;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage();
        }
    }

    public void TakeDamage()
    {
        Debug.Log("Took Damage");
        OnDamageTaken.Invoke();
    }
}
