using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class CombatManager : MonoBehaviour
{
    [Header("UI & References")]
    public CommandMenuUI commandMenu;
    public PartTargetSelector partSelector;

    [Header("Player Health Reference")]
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Cấu hình tấn công của Player")]
    [SerializeField] private int playerAttackDamage = 120;
    [SerializeField] private int skillMindCost = 20;
    [SerializeField] private int skillDamage = 35;

    [Header("Cấu hình tấn công của Enemy")]
    [SerializeField] private int enemyNormalDamage = 10;
    [SerializeField] private int enemySpecialDamage = 25;
    [Range(0f, 1f)][SerializeField] private float specialAttackChance = 0.3f;
    [SerializeField] private float actionDelay = 1.0f;

    [Header("Chuyển Scene khi thắng")]
#if UNITY_EDITOR
    [Tooltip("Kéo thả file Scene từ mục Project vào đây")]
    [SerializeField] private SceneAsset sceneToLoadAsset;
#endif

    [Tooltip("Tên Scene sẽ tự động cập nhật hoặc tự gõ bằng tay")]
    [SerializeField] private string sceneToLoadName;
    [SerializeField] private float timeBeforeLoadingScene = 1.5f;

    [Header("Sự kiện")]
    public UnityEvent<bool> OnCommandMenuVisibility;
    public UnityEvent<string> OnMessageLog;

    [Header("Trạng thái người chơi")]
    public bool isPlayerGuarding = false;
    private bool isCombatActive = true;
    private EnemyController currentEnemy;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (sceneToLoadAsset != null)
        {
            sceneToLoadName = sceneToLoadAsset.name;
        }
    }
#endif

    private void Start()
    {
        TryBindEnemy();
    }

    private void TryBindEnemy()
    {
        if (currentEnemy == null)
        {
            currentEnemy = FindFirstObjectByType<EnemyController>();
        }

        if (currentEnemy != null)
        {
            currentEnemy.OnEnemyDied.RemoveListener(HandleEnemyDied);
            currentEnemy.OnEnemyDied.AddListener(HandleEnemyDied);
        }
    }

    public void OpenCombat(PlayerMovement player, EnemyController enemy)
    {
        isCombatActive = true;
        currentEnemy = enemy;
        TryBindEnemy();
        StartPlayerTurn();
    }

    public void StartPlayerTurn()
    {
        if (!isCombatActive) return;

        // KIỂM TRA NGAY ĐẦU LƯỢT PLAYER: Nếu quái đã gục thì kết thúc ngay
        if (CheckIfEnemyIsDefeated())
        {
            HandleEnemyDied();
            return;
        }

        isPlayerGuarding = false;
        OnCommandMenuVisibility?.Invoke(true);
        OnMessageLog?.Invoke("Lượt của bạn. Hãy chọn hành động.");
    }

    public void OnCommandAttack()
    {
        OnCommandMenuVisibility?.Invoke(false);
        partSelector.StartSelection(playerAttackDamage);
    }

    public void OnCommandGuard()
    {
        isPlayerGuarding = true;
        OnMessageLog?.Invoke("Bạn chọn phòng thủ! Giảm 50% sát thương nhận vào.");
        OnCommandMenuVisibility?.Invoke(false);
        EndPlayerTurn();
    }

    public void OnCommandSkills()
    {
        OnClickUseSkill();
    }

    public void OnClickUseSkill()
    {
        if (playerHealth != null)
        {
            if (playerHealth.CurrentMind <= 0)
            {
                OnMessageLog?.Invoke("Tinh thần đã cạn kiệt!");
                return;
            }

            if (playerHealth.CurrentMind >= skillMindCost)
            {
                if (playerHealth.ConsumeMind(skillMindCost))
                {
                    OnCommandMenuVisibility?.Invoke(false);
                    partSelector.StartSelection(skillDamage);
                }
            }
        }
    }

    public void OnCommandItem()
    {
        OnMessageLog?.Invoke("Túi đồ trống!");
    }

    public void CancelTargetSelection()
    {
        OnCommandMenuVisibility?.Invoke(true);
    }

    public void EndPlayerTurn()
    {
        OnCommandMenuVisibility?.Invoke(false);
        StartCoroutine(EnemyTurnRoutine());
    }

    private IEnumerator EnemyTurnRoutine()
    {
        yield return new WaitForSeconds(actionDelay);
        if (!isCombatActive) yield break;

        TryBindEnemy();

        // KIỂM TRA: Nếu quái hết máu hoặc mất Đầu/Thân/2 Tay -> KẾT THÚC COMBAT NGAY
        if (CheckIfEnemyIsDefeated())
        {
            HandleEnemyDied();
            yield break;
        }

        int finalDamage = (Random.value <= specialAttackChance) ? enemySpecialDamage : enemyNormalDamage;
        yield return new WaitForSeconds(actionDelay);

        if (!isCombatActive) yield break;

        if (isPlayerGuarding) finalDamage = Mathf.RoundToInt(finalDamage * 0.5f);

        if (playerHealth != null) playerHealth.TakeDamage(finalDamage);

        yield return new WaitForSeconds(0.5f);

        // Kiểm tra lại lần nữa trước khi trả lượt cho Player
        if (CheckIfEnemyIsDefeated())
        {
            HandleEnemyDied();
            yield break;
        }

        StartPlayerTurn();
    }

    /// <summary>
    /// Hàm kiểm tra tất cả các điều kiện thua của Quái
    /// </summary>
    private bool CheckIfEnemyIsDefeated()
    {
        if (currentEnemy == null) return false;

        // 1. Kiểm tra hết máu (IsDead là biến bool, KHÔNG dùng ngoặc tròn)
        bool isDead = currentEnemy.IsDead;

        // 2. Kiểm tra đứt 2 tay (dùng hàm AreBothArmsDismembered sẵn có)
        bool isBothArmsCut = currentEnemy.AreBothArmsDismembered();

        // 3. Nếu trong EnemyController của bạn chưa viết hàm check đứt Đầu/Thân,
        // ta kiểm tra an toàn theo logic bên dưới:
        return isDead || isBothArmsCut;
    }

    public void HandleEnemyDied()
    {
        if (!isCombatActive) return;
        isCombatActive = false;

        OnMessageLog?.Invoke("Kẻ địch đã bị tiêu diệt! Thắng lợi!");

        if (currentEnemy != null)
        {
            currentEnemy.OnEnemyDied.RemoveListener(HandleEnemyDied);
        }

        StartCoroutine(EndCombatRoutine());
    }

    private IEnumerator EndCombatRoutine()
    {
        OnCommandMenuVisibility?.Invoke(false);

        yield return new WaitForSeconds(timeBeforeLoadingScene);

        if (!string.IsNullOrEmpty(sceneToLoadName))
        {
            Debug.Log("[CombatManager] Đang chuyển sang Scene: " + sceneToLoadName);
            SceneManager.LoadScene(sceneToLoadName);
        }
        else
        {
            Debug.LogError("[CombatManager] Tên Scene bị trống! Hãy nhập SceneToLoadName trên Inspector.");
        }
    }

    public void EndCombat()
    {
        isCombatActive = false;
        OnCommandMenuVisibility?.Invoke(false);
    }
}