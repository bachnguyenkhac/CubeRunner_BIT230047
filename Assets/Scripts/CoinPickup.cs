using UnityEngine;

/// <summary>
/// Nhặt Coin: Coin có Collider2D đặt "Is Trigger".
/// Khi Player (có tag "Player") đi vào vùng trigger -> cộng điểm và xoá Coin.
/// </summary>
public class CoinPickup : MonoBehaviour
{
    [SerializeField] private int scoreValue = 1;

    // OnTriggerEnter2D chỉ được gọi khi ít nhất một trong hai collider là Trigger
    // và có ít nhất một Rigidbody2D (Player có Rigidbody2D).
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CollectCoin(scoreValue);
        }

        Destroy(gameObject); // Coin biến mất
    }
}
