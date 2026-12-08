using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý điểm số, màn thắng và quay về Menu của Level1.
/// Gắn vào GameObject "GameManager" trong scene Level1.
/// </summary>
public class GameManager : MonoBehaviour
{
    // Singleton đơn giản để CoinPickup gọi được mà không cần kéo thả trong Inspector
    public static GameManager Instance { get; private set; }

    [SerializeField] private UnityEngine.UI.Text scoreText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private UnityEngine.UI.Text winText;

    private int score;
    private int totalCoins;

    void Awake()
    {
        Instance = this;
        MobileInput.ResetAll();   // tránh kẹt nút cảm ứng khi chuyển scene
        Time.timeScale = 1f;
        Application.targetFrameRate = 60;
    }

    void Start()
    {
        // Đếm toàn bộ Coin đang có trong scene
        totalCoins = FindObjectsByType<CoinPickup>(FindObjectsSortMode.None).Length;
        UpdateScoreUI();
        Debug.Log($"[Level1] Bắt đầu màn chơi! Có {totalCoins} đồng xu cần nhặt.");
    }

    /// <summary>Được CoinPickup gọi khi Player chạm vào Coin.</summary>
    public void CollectCoin(int value)
    {
        score += value;
        UpdateScoreUI();
        Debug.Log($"[Coin] Đã nhặt 1 xu. Điểm = {score}/{totalCoins}");

        if (score >= totalCoins)
        {
            Win();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"ĐIỂM: {score} / {totalCoins}";
        }
    }

    // Thắng khi nhặt hết Coin: hiện thông báo và nút về Menu
    void Win()
    {
        Debug.Log("[Level1] THẮNG RỒI! Đã nhặt đủ toàn bộ Coin.");
        if (winPanel != null) winPanel.SetActive(true);
        if (winText != null) winText.text = $"BẠN ĐÃ THẮNG!\nĐiểm: {score}/{totalCoins}";
        Time.timeScale = 0f; // tạm dừng game
    }

    // Gắn vào nút "Về Menu" trong màn thắng
    public void BackToMenu()
    {
        Time.timeScale = 1f;
        MobileInput.ResetAll();
        SceneManager.LoadScene("Menu");
    }
}
