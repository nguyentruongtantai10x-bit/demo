using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

/// <summary>
/// Khi PlayerHealth báo player chết, script này sẽ:
/// 1. Khóa điều khiển của player lại.
/// 2. Bật panel video và phát đoạn cutscene chết.
/// 3. Khi video phát xong (hoặc người chơi bấm skip) -> load về scene Main Menu.
///
/// Gắn script này vào cùng GameObject với PlayerHealth (hoặc 1 GameManager riêng
/// rồi kéo tham chiếu PlayerHealth vào Inspector).
/// </summary>
[RequireComponent(typeof(PlayerHealth))]
public class PlayerDeathSequence : MonoBehaviour
{
    [Header("Tham chiếu")]
    [SerializeField] private PlayerHealth playerHealth;
    [Tooltip("Script điều khiển di chuyển của player, sẽ bị tắt (enabled = false) khi chết.")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Video khi chết")]
    [Tooltip("Component VideoPlayer dùng để phát đoạn video. Đặt trên 1 Canvas riêng (RawImage) hoặc gắn trực tiếp lên Camera.")]
    [SerializeField] private VideoPlayer deathVideoPlayer;
    [Tooltip("Kéo file video (.mp4, .mov, .webm...) của bạn vào đây.")]
    [SerializeField] private VideoClip deathVideoClip;
    [Tooltip("GameObject chứa panel/canvas hiển thị video. Nên để tắt sẵn (inactive) trong Inspector.")]
    [SerializeField] private GameObject deathVideoPanel;

    [Header("Sau khi video kết thúc")]
    [Tooltip("Tên scene Main Menu, PHẢI được thêm vào File > Build Settings > Scenes In Build.")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Tùy chọn")]
    [Tooltip("Cho phép người chơi bấm phím để bỏ qua video.")]
    [SerializeField] private bool allowSkip = true;
    [SerializeField] private KeyCode skipKey = KeyCode.Escape;

    private bool _isPlayingDeathVideo = false;

    private void Awake()
    {
        if (playerHealth == null) playerHealth = GetComponent<PlayerHealth>();
        if (deathVideoPanel != null) deathVideoPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnPlayerDied.AddListener(HandlePlayerDied);
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnPlayerDied.RemoveListener(HandlePlayerDied);
        }
        if (deathVideoPlayer != null)
        {
            deathVideoPlayer.loopPointReached -= HandleVideoFinished;
        }
    }

    private void Update()
    {
        if (_isPlayingDeathVideo && allowSkip && Input.GetKeyDown(skipKey))
        {
            HandleVideoFinished(deathVideoPlayer);
        }
    }

    private void HandlePlayerDied()
    {
        if (_isPlayingDeathVideo) return; // tránh phát video 2 lần nếu OnPlayerDied bị gọi trùng
        _isPlayingDeathVideo = true;

        Debug.Log($"[{nameof(PlayerDeathSequence)}] Player chết - phát cutscene.");

        // Khóa điều khiển player lại ngay lập tức
        if (playerMovement != null) playerMovement.enabled = false;

        if (deathVideoPlayer == null || deathVideoClip == null)
        {
            Debug.LogWarning($"[{nameof(PlayerDeathSequence)}] Chưa gán VideoPlayer hoặc VideoClip trong Inspector, bỏ qua cutscene và load thẳng Main Menu.");
            LoadMainMenu();
            return;
        }

        if (deathVideoPanel != null) deathVideoPanel.SetActive(true);

        deathVideoPlayer.clip = deathVideoClip;
        deathVideoPlayer.loopPointReached += HandleVideoFinished;
        deathVideoPlayer.Play();
    }

    private void HandleVideoFinished(VideoPlayer vp)
    {
        if (deathVideoPlayer != null)
        {
            deathVideoPlayer.loopPointReached -= HandleVideoFinished;
            deathVideoPlayer.Stop();
        }
        LoadMainMenu();
    }

    private void LoadMainMenu()
    {
        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogError($"[{nameof(PlayerDeathSequence)}] Chưa đặt tên scene Main Menu trong Inspector.");
            return;
        }
        SceneManager.LoadScene(mainMenuSceneName);
    }
}