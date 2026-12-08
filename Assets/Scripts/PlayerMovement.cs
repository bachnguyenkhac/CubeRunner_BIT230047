using UnityEngine;

/// <summary>
/// Điều khiển Player di chuyển theo 4 hướng.
/// - Trên PC: dùng Input.GetAxis("Horizontal") / Input.GetAxis("Vertical")
///   (phím A/D, W/S hoặc các phím mũi tên).
/// - Trên Android: dùng thêm D-pad cảm ứng (MobileInput).
/// Script gắn vào GameObject "Player" (đã có Rigidbody2D + BoxCollider2D).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    // [SerializeField] private: vẫn hiện trong Inspector để chỉnh,
    // nhưng không bị truy cập từ script khác (khác với public).
    [SerializeField] private float speed = 6f;

    // Giãn cách ghi Debug.Log khi di chuyển (minh chứng cho yêu cầu A9 - Logcat).
    [SerializeField] private float logInterval = 1f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private float logTimer;

    void Awake()
    {
        // Lấy component Rigidbody2D đã gắn trên Player
        rb = GetComponent<Rigidbody2D>();
    }

    // Update() được gọi MỘT LẦN MỖI FRAME (trước khi Unity render frame đó).
    void Update()
    {
        // Input.GetAxis trả về giá trị trong khoảng -1..1 (có nội suy mượt)
        float horizontal = Input.GetAxis("Horizontal"); // A/D hoặc ←/→
        float vertical = Input.GetAxis("Vertical");     // W/S hoặc ↑/↓

        // Tạo Vector2 hướng di chuyển từ bàn phím
        moveInput = new Vector2(horizontal, vertical);

        // Nếu có bấm nút cảm ứng trên Android thì ưu tiên hướng cảm ứng
        if (MobileInput.Direction != Vector2.zero)
        {
            moveInput = MobileInput.Direction;
        }

        // Chuẩn hoá để đi chéo không nhanh hơn đi thẳng
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        // Nhân Time.deltaTime để tốc độ di chuyển không phụ thuộc vào FPS:
        // máy 30 FPS hay 144 FPS thì Player vẫn đi cùng một tốc độ (mét/giây).
        Vector2 movement = moveInput * speed * Time.deltaTime;

        // Di chuyển Rigidbody2D -> vẫn va chạm được với 4 bức tường
        rb.MovePosition(rb.position + movement);

        // Ghi log minh chứng (xem trong Console của Editor hoặc Logcat của Android)
        if (moveInput != Vector2.zero)
        {
            logTimer -= Time.deltaTime;
            if (logTimer <= 0f)
            {
                Debug.Log($"[Player] Đang di chuyển hướng {moveInput} | speed = {speed}");
                logTimer = logInterval;
            }
        }
        else
        {
            logTimer = 0f;
        }
    }
}
