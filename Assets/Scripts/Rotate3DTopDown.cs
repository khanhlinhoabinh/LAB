using UnityEngine;
using TMPro;

public class Rotate3DTopDown : MonoBehaviour
{
    public TextMeshProUGUI angleText;

    void Update()
    {
        // 1) Bắn tia từ Camera xuống mặt sàn
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 mousePos = hit.point;
            mousePos.y = transform.position.y; // giữ cùng độ cao với Player

            // 2) Tính hướng
            Vector3 direction = (mousePos - transform.position).normalized;

            // 3) Tính góc có dấu trên mặt phẳng XZ
            float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

            // 4) Xoay Player
            transform.rotation = Quaternion.Euler(0, angle, 0);

            // 5) Hiển thị góc
            if (angleText != null)
                angleText.text = "Angle: " + angle.ToString("F1");
        }
    }
}
