using UnityEngine;

/// <summary>
/// Điều phối toàn bộ UI trận đấu. Lắng nghe CombatManager để biết khi nào
/// hiện menu lệnh (Attack/Skills/Guard/Item) và khi nào hiện dòng thông báo
/// (kiểu "You feel strong killing intent..."). Việc chọn bộ phận + highlight
/// đã được CombatManager tự xử lý bằng phím trái/phải/Space, nên CombatUI
/// không cần can thiệp vào phần đó - chỉ cần ẩn/hiện menu lệnh đúng lúc.
/// </summary>
public class CombatUI : MonoBehaviour
{
    [Header("Tham chiếu logic")]
    [SerializeField] private CombatManager combatManager;

    [Header("Các panel con")]
    [SerializeField] private GameObject commandMenuPanel;
    [SerializeField] private GameObject partyStatusPanel; // luôn hiện suốt combat, không cần ẩn/hiện theo state

    [Header("Các script UI con")]
    [SerializeField] private MessageLogUI messageLog;
    [SerializeField] private CommandMenuUI commandMenu;

    private void OnEnable()
    {
        if (combatManager == null)
        {
            Debug.LogWarning($"[{nameof(CombatUI)}] Chưa gán CombatManager trong Inspector.");
            return;
        }

        combatManager.OnCommandMenuVisibility.AddListener(HandleCommandMenuVisibility);
        combatManager.OnMessageLog.AddListener(HandleMessageLog);
    }

    private void OnDisable()
    {
        if (combatManager == null) return;

        combatManager.OnCommandMenuVisibility.RemoveListener(HandleCommandMenuVisibility);
        combatManager.OnMessageLog.RemoveListener(HandleMessageLog);
    }

    /// <summary>
    /// Bật/tắt panel menu lệnh. Việc bật/tắt input chọn bộ phận đã được
    /// CombatManager tự lo (biến isChoosingCommand trong Update()),
    /// nên CombatUI chỉ cần lo phần hiển thị.
    /// </summary>
    private void HandleCommandMenuVisibility(bool isVisible)
    {
        if (commandMenuPanel != null) commandMenuPanel.SetActive(isVisible);
    }

    private void HandleMessageLog(string message)
    {
        if (messageLog != null) messageLog.ShowMessage(message);
    }
}