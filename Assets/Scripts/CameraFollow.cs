using UnityEngine;

/// <summary>
/// Camera đi theo Player (có giới hạn trong phạm vi màn chơi
/// để không nhìn thấy vùng trống bên ngoài).
/// Gắn vào Main Camera trong scene Level1.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;              // Player
    [SerializeField] private float smoothTime = 0.15f;      // độ mượt
    [SerializeField] private Vector2 levelMin = new Vector2(-15f, -9f);
    [SerializeField] private Vector2 levelMax = new Vector2(15f, 9f);

    private Vector3 velocity;

    void LateUpdate()
    {
        if (target == null) return;

        Camera cam = GetComponent<Camera>();
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        // Giới hạn tâm camera để mép màn hình không vượt ra ngoài level
        float x = target.position.x;
        float y = target.position.y;

        if (levelMax.x - levelMin.x > halfWidth * 2f)
            x = Mathf.Clamp(x, levelMin.x + halfWidth, levelMax.x - halfWidth);

        if (levelMax.y - levelMin.y > halfHeight * 2f)
            y = Mathf.Clamp(y, levelMin.y + halfHeight, levelMax.y - halfHeight);

        Vector3 desired = new Vector3(x, y, -10f);
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}
