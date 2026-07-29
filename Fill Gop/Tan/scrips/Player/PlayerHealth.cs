using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Body (Máu gốc)")]
    [SerializeField] private int maxBody = 100;
    private int currentBody;

    [Header("Mind (Tinh thần / Năng lượng dùng Skill)")]
    [SerializeField] private int maxMind = 100;
    private int currentMind;

    [Header("UI Sliders & Text")]
    [SerializeField] private Slider bodySlider;
    [SerializeField] private Slider mindSlider;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TMP_Text mindText;

    [Header("Sự kiện Player")]
    public UnityEvent OnPlayerDied;

    public int CurrentBody => currentBody;
    public int CurrentMind => currentMind;

    private void Awake()
    {
        currentBody = maxBody;
        currentMind = maxMind;
        UpdateUI();
    }

    /// <summary>
    /// Nhận sát thương từ Enemy: Trừ thẳng vào Body (Máu gốc).
    /// </summary>
    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;

        // Enemy tấn công chỉ trừ vào Body, không chạm vào Mind nữa
        currentBody = Mathf.Max(0, currentBody - damage);

        UpdateUI();

        if (currentBody <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Sử dụng Skill: Tiêu hao lượng Mind tương ứng. 
    /// Trả về true nếu đủ Mind để dùng, false nếu không đủ.
    /// </summary>
    public bool ConsumeMind(int amount)
    {
        if (amount <= 0) return true; // Skill không tốn Mind

        // Chặn tuyệt đối nếu Mind đã về 0 hoặc không đủ dùng
        if (currentMind <= 0 || currentMind < amount)
        {
            Debug.Log("Tinh thần đã cạn kiệt (Mind = 0), không thể dùng kỹ năng!");
            return false;
        }

        currentMind -= amount;
        UpdateUI();
        return true; // Dùng skill thành công
    }

    /// <summary>
    /// Hồi phục Mind (nếu cần dùng item hoặc nghỉ ngơi)
    /// </summary>
    public void RestoreMind(int amount)
    {
        currentMind = Mathf.Min(maxMind, currentMind + amount);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (bodySlider != null)
        {
            bodySlider.maxValue = maxBody;
            bodySlider.value = currentBody;
        }

        if (mindSlider != null)
        {
            mindSlider.maxValue = maxMind;
            mindSlider.value = currentMind;
        }

        if (bodyText != null) bodyText.text = currentBody.ToString();
        if (mindText != null) mindText.text = currentMind.ToString();
    }

    private void Die()
    {
        Debug.Log("Player đã chết do Body về 0!");

        // Kích hoạt sự kiện chết
        OnPlayerDied?.Invoke();

        PlayerDeathSequence deathSeq = GetComponent<PlayerDeathSequence>();
        if (deathSeq != null)
        {
            // deathSeq.TriggerDeath(); 
        }

        CombatManager combatMgr = FindFirstObjectByType<CombatManager>();
        if (combatMgr != null)
        {
            combatMgr.EndCombat();
        }
    }
}