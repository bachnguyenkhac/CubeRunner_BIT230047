using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Xử lý nút Play / Thoát ở scene Menu.
/// Gắn vào GameObject "MenuManager" trong scene Menu.
/// </summary>
public class MenuController : MonoBehaviour
{
    void Start()
    {
        MobileInput.ResetAll();
        Time.timeScale = 1f;
        Application.targetFrameRate = 60;

        // (Tuỳ chọn) Cho phép chạy thẳng vào Level1 khi test tự động:
        // CubeRunner.exe -level1
        foreach (string arg in System.Environment.GetCommandLineArgs())
        {
            if (arg == "-level1")
            {
                PlayGame();
                break;
            }
        }
    }

    // Gắn vào sự kiện OnClick của nút "PLAY"
    public void PlayGame()
    {
        Debug.Log("[Menu] Bấm PLAY -> chuyển sang scene Level1");
        SceneManager.LoadScene("Level1");
    }

    // Gắn vào sự kiện OnClick của nút "THOÁT"
    public void QuitGame()
    {
        Debug.Log("[Menu] Thoát game");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
