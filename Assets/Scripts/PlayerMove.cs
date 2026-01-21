using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 moveDir;

    void Update()
    {
        float x = Input.GetAxis("Horizontal"); // A/D
        float z = Input.GetAxis("Vertical");   // W/S

        moveDir = new Vector3(x, 0, z);

        // === QUAN TRỌNG: NORMALIZE ===
        moveDir = moveDir.normalized;

        transform.position += moveDir * speed * Time.deltaTime;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + moveDir);
    }
}
