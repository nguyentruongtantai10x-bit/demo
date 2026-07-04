using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Đại diện cho một bộ phận cơ thể của quái vật (tay, chân, đầu, thân...).
/// Có thể nhận sát thương riêng lẻ và bị "chặt đứt" khi hết máu.
/// </summary>
public class EnemyPart : MonoBehaviour
{
    [Header("Cấu hình bộ phận")]
    [SerializeField] private string partName;       // Tên (Ví dụ: Tay Phải)
    [SerializeField] private int maxHP = 20;         // Máu tối đa của bộ phận
    [SerializeField] private bool isVital = false;   // Thân/Đầu -> mất là chết

    [Header("Hiệu ứng khi bị chặt đứt")]
    [Tooltip("Prefab bộ phận rời để spawn thay thế (ví dụ mảnh xương/máu me). " +
             "Để trống nếu muốn tự bộ phận này ẩn đi ngay, không cần prefab riêng.")]
    [SerializeField] private GameObject detachedPartPrefab;
    [SerializeField] private float destroyDelay = 5f;  // Sau bao lâu thì dọn dẹp object rời (0 = không tự huỷ)

    [Header("Sự kiện (kéo thả trong Inspector hoặc nghe qua code)")]
    public UnityEvent<int> OnDamaged;      // Bắn ra lượng damage vừa nhận, cho UI/VFX
    public UnityEvent OnDismembered;       // Bắn ra khi bộ phận bị chặt đứt
    public UnityEvent OnVitalPartLost;     // Bắn ra khi bộ phận trọng yếu mất -> báo cho EnemyController biết để xử lý chết

    public int CurrentHP { get; private set; }
    public bool IsDismembered { get; private set; }
    public string PartName => partName;
    public bool IsVital => isVital;

    [Header("Highlight khi được chọn (tùy chọn)")]
    [SerializeField] private Color highlightColor = new Color(1f, 0.4f, 0.4f); // đỏ nhạt
    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;

    // Giữ tham chiếu mảnh rời đang tồn tại ngoài scene, để dọn tập trung khi quái chết
    private GameObject _spawnedPiece;

    /// <summary>
    /// Bật/tắt highlight khi bộ phận này được chọn làm mục tiêu (bằng phím trái/phải).
    /// Không bắt buộc phải có SpriteRenderer - nếu không có thì bỏ qua, không lỗi.
    /// </summary>
    public void SetHighlighted(bool isSelected)
    {
        if (_spriteRenderer == null) return;
        _spriteRenderer.color = isSelected ? highlightColor : _originalColor;
    }

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer != null) _originalColor = _spriteRenderer.color;

        // Dùng Awake để đảm bảo CurrentHP luôn sẵn sàng trước Start()
        ResetPart();
    }

    /// <summary>
    /// Reset lại trạng thái bộ phận. Gọi hàm này khi dùng Object Pooling
    /// (thay vì trông chờ Start() chạy lại).
    /// </summary>
    public void ResetPart()
    {
        CurrentHP = maxHP;
        IsDismembered = false;
        gameObject.SetActive(true);

        // Nếu part được tái sử dụng qua Object Pooling, dọn luôn mảnh rời cũ (nếu còn)
        DestroyDetachedPiece();
    }

    /// <summary>
    /// Nhận sát thương. Trả về true nếu bộ phận bị chặt đứt ngay lần này.
    /// </summary>
    public bool TakeDamage(int damage)
    {
        if (IsDismembered) return false;
        if (damage <= 0) return false; // Chặn damage âm hoặc bằng 0

        CurrentHP = Mathf.Max(0, CurrentHP - damage);
        OnDamaged?.Invoke(damage);

#if UNITY_EDITOR
        Debug.Log($"{partName} bị chém! Máu còn: {CurrentHP}");
#endif

        if (CurrentHP <= 0)
        {
            Dismember();
            return true;
        }
        return false;
    }

    private void Dismember()
    {
        if (IsDismembered) return;
        IsDismembered = true;

#if UNITY_EDITOR
        Debug.Log($"{partName} ĐÃ BỊ CHẶT ĐỨT!");
#endif

        OnDismembered?.Invoke();

        if (isVital)
        {
            // Không tự ý giết quái vật ở đây - chỉ báo ra ngoài.
            // EnemyController sẽ lắng nghe sự kiện này và quyết định logic chết,
            // tránh việc EnemyPart "biết quá nhiều" về toàn bộ quái vật.
            OnVitalPartLost?.Invoke();
        }

        if (detachedPartPrefab != null)
        {
            // Cách 1: Spawn một object rời riêng (ví dụ hình ảnh mảnh xương/máu me tĩnh).
            SpawnDetachedPiece();
        }

        // Bộ phận gốc luôn biến mất ngay lập tức - không còn vật lý văng/rơi,
        // phù hợp combat theo lượt kiểu Fear & Hunger.
        transform.SetParent(null);
        gameObject.SetActive(false);

        if (destroyDelay > 0f)
        {
            Destroy(gameObject, destroyDelay);
        }
    }

    /// <summary>
    /// Spawn một mảnh bộ phận rời (tĩnh, không vật lý) tại vị trí hiện tại.
    /// </summary>
    private void SpawnDetachedPiece()
    {
        _spawnedPiece = Instantiate(detachedPartPrefab, transform.position, transform.rotation);

        if (destroyDelay > 0f)
        {
            Destroy(_spawnedPiece, destroyDelay);
        }
    }

    /// <summary>
    /// Dọn mảnh rời (nếu có) ngay lập tức. Gọi từ EnemyController khi quái chết,
    /// để tất cả hiệu ứng chặt đứt biến mất đồng bộ với xác quái, không lệch thời gian.
    /// Gọi Destroy() trên object đã lỡ được lên lịch huỷ trước đó vẫn an toàn, Unity chỉ huỷ ngay.
    /// </summary>
    public void DestroyDetachedPiece()
    {
        if (_spawnedPiece != null)
        {
            Destroy(_spawnedPiece);
            _spawnedPiece = null;
        }
    }

    // Hàm test nhanh: click chuột trái là bộ phận biến mất ngay (gây đủ damage để giết luôn).
    // LƯU Ý: tên method Unity nhận diện là "OnMouseDown" (không phải "OnSpacedown" - lỗi cũ khiến
    // hàm này không bao giờ được gọi). Cần một Collider2D bất kỳ gắn trên object này để hoạt động,
    // và chỉ chạy trên Editor/PC (chuột), không hoạt động trên mobile touch.
    private void OnMouseDown()
    {
        TakeDamage(CurrentHP);
    }
}