using UnityEngine;

public class TurretRotate : MonoBehaviour
{
    public Transform target;
    public float rotateSpeed = 2f;

    void Update()
    {
        // 1) Tính hướng nhìn
        Vector3 direction = target.position - transform.position;

        // 2) Tạo Quaternion mục tiêu (LookAt)
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // === CHẾ ĐỘ 1: XOAY MƯỢT (Slerp) ===
        //transform.rotation = Quaternion.Slerp(
        //    transform.rotation,
        //    targetRotation,
        //    rotateSpeed * Time.deltaTime
        //);

        // === CHẾ ĐỘ 2: XOAY TRỰC TIẾP (bỏ comment để test) ===
         transform.rotation = targetRotation;
    }
}
