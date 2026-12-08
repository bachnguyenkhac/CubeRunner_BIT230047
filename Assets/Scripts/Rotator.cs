using UnityEngine;

/// <summary>
/// Xoay vật phẩm tại chỗ quanh trục Z (dùng cho Coin).
/// transform.Rotate(0, 0, góc) quay quanh trục Z, đơn vị là độ (degree).
/// Nhân Time.deltaTime để tốc độ xoay giống nhau trên mọi máy.
/// </summary>
public class Rotator : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 180f; // độ/giây

    void Update()
    {
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}
