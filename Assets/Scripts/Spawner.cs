using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prefab;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("ĐÃ BẤM I");   // 👈 thêm dòng này
            Instantiate(prefab, new Vector3(2, 0, 0), Quaternion.identity);
        }
    }
}
