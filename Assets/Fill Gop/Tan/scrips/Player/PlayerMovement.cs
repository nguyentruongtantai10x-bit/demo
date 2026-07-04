using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Combat")]
    [Tooltip("Tag gán cho GameObject quái vật (ví dụ: gán tag 'QuaiVat_Stickman' cho quái)")]
    [SerializeField] private string enemyTag = "QuaiVat_Stickman";

    [Tooltip("Panel UI Combat, kéo thả vào đây. Sẽ được bật lên khi va chạm quái vật")]
    [SerializeField] private GameObject combatPanel;

    [Tooltip("Kéo thả CombatManager vào đây")]
    [SerializeField] private CombatManager combatManager;

    private Rigidbody2D rb;
    private bool isInCombat = false;

    void Awake()
    {
        // Vẫn lấy Rigidbody2D vì Collider2D cần Rigidbody2D trên 1 trong 2 object
        // để sự kiện OnCollisionEnter2D / OnTriggerEnter2D hoạt động đúng.
        rb = GetComponent<Rigidbody2D>();
    }

    // Dùng khi Collider của quái vật KHÔNG phải Is Trigger
    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryStartCombat(collision.collider);
    }

    // Dùng khi Collider của quái vật CÓ đánh dấu Is Trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        TryStartCombat(other);
    }

    private void TryStartCombat(Collider2D other)
    {
        if (isInCombat) return;
        if (!other.CompareTag(enemyTag)) return; // CompareTag nhanh hơn so sánh chuỗi ==

        // Lấy EnemyController từ object quái vật
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy == null)
        {
            Debug.LogWarning($"[{nameof(PlayerMovement)}] '{other.gameObject.name}' không có EnemyController!");
            return;
        }

        Debug.Log($"[{nameof(PlayerMovement)}] Va chạm với {enemy.gameObject.name} - bắt đầu combat!");

        // Kiểm tra CombatManager
        if (combatManager == null)
        {
            Debug.LogError($"[{nameof(PlayerMovement)}] CombatManager chưa được gán! Hãy kéo thả CombatManager vào Inspector.");
            return;
        }

        // Gọi CombatManager để mở combat
        combatManager.OpenCombat(this, enemy);

        isInCombat = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Dừng luôn vận tốc vật lý đang có (nếu có lực nào khác tác động)
        }
    }

    // Gọi hàm này từ script CombatManager/nút "Thoát combat" khi trận đấu kết thúc
    public void EndCombat()
    {
        Debug.Log($"[{nameof(PlayerMovement)}] EndCombat được gọi!");
        isInCombat = false;
        if (combatPanel != null)
        {
            combatPanel.SetActive(false);
        }
    }
}