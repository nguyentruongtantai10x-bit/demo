using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class EnemyController : MonoBehaviour
{
    [Header("Sự kiện")]
    public UnityEvent OnEnemyDied;

    [Header("Sau khi chết")]
    [SerializeField] private float destroyDelayAfterDeath = 2f;

    [Header("Quản lý Tay (Kéo thả các bộ phận tay vào đây)")]
    [SerializeField] private List<EnemyPart> armParts = new List<EnemyPart>();

    public bool IsDead { get; private set; } = false;

    private EnemyPart[] parts;
    private Collider2D[] colliders;

    private void Awake()
    {
        parts = GetComponentsInChildren<EnemyPart>(includeInactive: true);
        colliders = GetComponentsInChildren<Collider2D>(includeInactive: true);

        foreach (var part in parts)
        {
            part.OnVitalPartLost.AddListener(HandleVitalPartLost);
        }
    }

    private void OnDestroy()
    {
        if (parts == null) return;
        foreach (var part in parts)
        {
            if (part != null) part.OnVitalPartLost.RemoveListener(HandleVitalPartLost);
        }
    }

    public List<EnemyPart> GetAliveParts()
    {
        var alive = new List<EnemyPart>();
        foreach (var part in parts)
        {
            if (part != null && part.gameObject.activeInHierarchy && !part.IsDismembered)
            {
                alive.Add(part);
            }
        }
        return alive;
    }

    /// <summary>
    /// KIỂM TRA: Xem tất cả các tay được gán trong danh sách đã đứt hết chưa.
    /// </summary>
    public bool AreBothArmsDismembered()
    {
        // Nếu chưa cấu hình danh sách tay nào trong Inspector thì coi như chưa mất tay
        if (armParts == null || armParts.Count == 0)
        {
            Debug.LogWarning("[EnemyController] Bạn chưa kéo thả các bộ phận tay vào danh sách 'Arm Parts' trong Inspector!");
            return false;
        }

        int dismemberedCount = 0;

        foreach (var arm in armParts)
        {
            if (arm != null)
            {
                Debug.Log($"[CheckArm] Kiểm tra tay '{arm.gameObject.name}' | Đã đứt: {arm.IsDismembered}");
                if (arm.IsDismembered)
                {
                    dismemberedCount++;
                }
            }
        }

        Debug.Log($"[CheckArm Tổng kết] Tổng số tay yêu cầu: {armParts.Count} | Số tay đã đứt: {dismemberedCount}");

        // Nếu tất cả các tay trong danh sách đều đã đứt
        return dismemberedCount >= armParts.Count;
    }

    private void HandleVitalPartLost()
    {
        if (IsDead) return;
        IsDead = true;

        foreach (var col in colliders)
        {
            if (col != null) col.enabled = false;
        }

        foreach (var part in parts)
        {
            if (part != null) part.DestroyDetachedPiece();
        }

        OnEnemyDied?.Invoke();

        if (destroyDelayAfterDeath > 0f)
        {
            Destroy(gameObject, destroyDelayAfterDeath);
        }
    }
}