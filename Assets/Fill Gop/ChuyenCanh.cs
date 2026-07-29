using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ChuyenCanh : MonoBehaviour
{
    [Header("Cấu Hình Cảnh")]
    [Tooltip("Viết y hệt tên file Scene (không ghi đường dẫn)")]
    public string tenSceneMoi;

    [Header("Lưu Vị Trí Player")]
    public string playerTag = "Player";

    // Dùng biến static → tồn tại xuyên suốt khi chuyển scene, không cần PlayerPrefs
    private static bool coViTriLuu = false;
    private static Vector3 viTriDaLuu;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Lưu vị trí Player hiện tại vào biến static
    private void LuuViTriPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player != null)
        {
            viTriDaLuu = player.transform.position;
            coViTriLuu = true;
            Debug.Log($"Đã lưu vị trí Player: {viTriDaLuu}");
        }
        else
        {
            Debug.LogWarning($"Không tìm thấy đối tượng tag '{playerTag}' để lưu vị trí!");
        }
    }

    // Gọi khi scene load xong → chờ 1 frame rồi mới đặt vị trí
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (coViTriLuu)
        {
            StartCoroutine(DatViTriSauFrame());
        }
    }

    // Chờ 1 frame để Player kịp khởi tạo xong rồi mới teleport
    private IEnumerator DatViTriSauFrame()
    {
        yield return null; // Chờ 1 frame

        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player != null)
        {
            player.transform.position = viTriDaLuu;
            Debug.Log($"Đã đặt Player về vị trí: {viTriDaLuu}");

            // Xóa sau khi dùng xong để lần sau không tự động teleport
            coViTriLuu = false;
        }
        else
        {
            Debug.LogWarning($"Không tìm thấy Player sau khi scene load!");
        }
    }

    // Chuyển đến scene chỉ định
    public void ChuyenDenScene()
    {
        if (!string.IsNullOrEmpty(tenSceneMoi))
        {
            LuuViTriPlayer();
            SceneManager.LoadScene(tenSceneMoi);
        }
        else
        {
            Debug.LogWarning("Chưa điền tên Scene cần chuyển!");
        }
    }

    // Quay về scene trước
    public void QuayLaiSceneTruoc()
    {
        LuuViTriPlayer();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    // Tải lại scene hiện tại, giữ nguyên vị trí
    public void TaiLaiScene()
    {
        LuuViTriPlayer();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Thoát game
    public void ThoatGame()
    {
        Application.Quit();
        Debug.Log("Đã thoát game (chỉ chạy khi xuất bản)");
    }
}