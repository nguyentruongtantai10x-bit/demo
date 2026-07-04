using UnityEngine;
using UnityEngine.SceneManagement;

public class ChuyenCanh : MonoBehaviour
{
    [Header("Cấu Hình Cảnh")]
    [Tooltip("Viết y hệt tên file Scene (không ghi đường dẫn)")]
    public string tenSceneMoi;

    // Chuyển cảnh ngay lập tức
    public void ChuyenDenScene()
    {
        if (!string.IsNullOrEmpty(tenSceneMoi))
        {
            SceneManager.LoadScene(tenSceneMoi);
        }
        else
        {
            Debug.LogWarning("Chưa điền tên Scene cần chuyển!");
        }
    }

    // Quay về cảnh trước đó
    public void QuayLaiSceneTruoc()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    // Tải lại cảnh hiện tại
    public void TaiLaiScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Thoát game
    public void ThoatGame()
    {
        Application.Quit();
        Debug.Log("Đã thoát game (chỉ chạy khi xuất bản)");
    }
}