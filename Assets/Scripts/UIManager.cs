using UnityEngine;

public class UIManager : MonoBehaviour
{
    // Biến này để dùng cho Mini Project bật/tắt menu settings
    public GameObject settingsPanel;

    public void StartGame()
    {
        Debug.Log("Chạy Game!");
        // Sau này bạn sẽ dùng: SceneManager.LoadScene("TênScene");
    }

    public void OpenOptions()
    {
        Debug.Log("Mở cài đặt!");
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    public void ExitGame()
    {
        Debug.Log("Thoát Game!");
        Application.Quit(); // Chỉ hoạt động khi đã build game ra file exe/apk
    }
}