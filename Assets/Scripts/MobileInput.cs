using UnityEngine;

/// <summary>
/// Trạng thái nút cảm ứng (D-pad) dùng chung cho toàn game.
/// MobileInput.Direction được PlayerMovement đọc mỗi frame.
/// </summary>
public static class MobileInput
{
    private static bool up, down, left, right;

    public static Vector2 Direction
    {
        get
        {
            Vector2 dir = Vector2.zero;
            if (up) dir.y += 1f;
            if (down) dir.y -= 1f;
            if (right) dir.x += 1f;
            if (left) dir.x -= 1f;

            // Đi chéo không nhanh hơn đi thẳng
            return dir.sqrMagnitude > 1f ? dir.normalized : dir;
        }
    }

    public static void Press(TouchButton.Direction dir)
    {
        Set(dir, true);
    }

    public static void Release(TouchButton.Direction dir)
    {
        Set(dir, false);
    }

    private static void Set(TouchButton.Direction dir, bool value)
    {
        switch (dir)
        {
            case TouchButton.Direction.Up: up = value; break;
            case TouchButton.Direction.Down: down = value; break;
            case TouchButton.Direction.Left: left = value; break;
            case TouchButton.Direction.Right: right = value; break;
        }
    }

    public static void ResetAll()
    {
        up = down = left = right = false;
    }
}
