using System.Collections.Generic;
using UnityEngine;

public class PartTargetSelector : MonoBehaviour
{
    [Header("Tham chiếu")]
    [SerializeField] private CombatManager combatManager;

    [Header("Danh sách bộ phận có thể nhắm tới")]
    [SerializeField] private List<EnemyPart> targetableParts = new List<EnemyPart>();

    [Header("Cấu hình phím")]
    [SerializeField] private KeyCode selectLeftKey = KeyCode.LeftArrow;
    [SerializeField] private KeyCode selectRightKey = KeyCode.RightArrow;
    [SerializeField] private KeyCode attackKey = KeyCode.Space;
    [SerializeField] private KeyCode cancelKey = KeyCode.Escape;

    [Header("Cấu hình tấn công mặc định")]
    public int attackDamage = 120; // Đã đổi thành public hoàn toàn để script khác dễ dàng can thiệp thay đổi vĩnh viễn
    [SerializeField] private damagepopup damagePopupPrefab;
    [SerializeField] private Vector3 popupOffset = new Vector3(0f, 0.5f, 0f);

    private int _currentIndex = 0; // Sửa lỗi gán 120 ở code cũ
    private bool isSelecting = false;
    private int currentDamageToDeal = 0; // Đổi thành private, không cần gán 150 mặc định vì sẽ được set lại ở StartSelection

    private void Awake()
    {
        if (combatManager == null)
        {
            combatManager = FindFirstObjectByType<CombatManager>();
        }
    }

    // Nhận vào lượng damage tùy chỉnh khi gọi
    public void StartSelection(int customDamage = -1)
    {
        isSelecting = true;
        _currentIndex = 0;

        // Nếu có truyền damage riêng (> 0), dùng damage đó. Nếu không, dùng sát thương mặc định.
        currentDamageToDeal = (customDamage > 0) ? customDamage : attackDamage;

        if (targetableParts.Count > 0 && !IsSelectable(targetableParts[_currentIndex]))
        {
            MoveSelection(1);
        }

        RefreshHighlight();
    }

    public void StopSelection()
    {
        isSelecting = false;
        foreach (var part in targetableParts)
        {
            if (part != null) part.SetHighlighted(false);
        }
    }

    private void Update()
    {
        if (!isSelecting) return;

        if (Input.GetKeyDown(selectLeftKey) || Input.GetKeyDown(KeyCode.A))
        {
            MoveSelection(-1);
        }
        else if (Input.GetKeyDown(selectRightKey) || Input.GetKeyDown(KeyCode.D))
        {
            MoveSelection(1);
        }

        if (Input.GetKeyDown(attackKey) || Input.GetKeyDown(KeyCode.Return))
        {
            AttackCurrentTarget();
        }

        if (Input.GetKeyDown(cancelKey))
        {
            StopSelection();
            combatManager?.CancelTargetSelection();
        }
    }

    private void MoveSelection(int direction)
    {
        int count = targetableParts.Count;
        if (count == 0) return;

        int checkedCount = 0;
        int index = _currentIndex;

        do
        {
            index = (index + direction + count) % count;
            checkedCount++;
        }
        while (!IsSelectable(targetableParts[index]) && checkedCount < count);

        if (!IsSelectable(targetableParts[index])) return;

        _currentIndex = index;
        RefreshHighlight();
    }

    private bool IsSelectable(EnemyPart part)
    {
        return part != null && !part.IsDismembered && part.gameObject.activeInHierarchy;
    }

    private void RefreshHighlight()
    {
        for (int i = 0; i < targetableParts.Count; i++)
        {
            EnemyPart part = targetableParts[i];
            if (part == null) continue;
            part.SetHighlighted(i == _currentIndex);
        }
    }

    private void AttackCurrentTarget()
    {
        if (targetableParts.Count == 0) return;

        EnemyPart target = targetableParts[_currentIndex];
        if (!IsSelectable(target)) return;

        // Gây sát thương
        target.TakeDamage(currentDamageToDeal);
        SpawnDamagePopup(target.transform.position, currentDamageToDeal);

        if (target.IsDismembered)
        {
            MoveSelection(1); // Chuyển mục tiêu nếu bộ phận bị phá hủy
        }

        StopSelection();

        if (combatManager != null)
        {
            combatManager.EndPlayerTurn();
        }
    }

    private void SpawnDamagePopup(Vector3 worldPosition, int damage)
    {
        if (damagePopupPrefab == null) return;
        damagepopup popup = Instantiate(damagePopupPrefab, worldPosition + popupOffset, Quaternion.identity);
        popup.Setup(damage);
    }
}