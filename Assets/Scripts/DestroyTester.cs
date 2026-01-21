using UnityEngine;

public class DestroyTester : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Destroy(gameObject);
        }
    }
}
