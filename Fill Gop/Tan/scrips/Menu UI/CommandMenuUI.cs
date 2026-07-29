using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class CommandMenuUI : MonoBehaviour
{
    [Header("Tham chiếu")]
    [SerializeField] private CombatManager combatManager;

    [Tooltip("Kéo object chứa chứa 4 nút này vào đây để ẩn/hiện toàn bộ bảng menu khi đánh")]
    [SerializeField] private GameObject menuContainer;

    [Header("Các nút bấm")]
    [SerializeField] private Button attackButton;
    [SerializeField] private Button skillsButton;
    [SerializeField] private Button guardButton;
    [SerializeField] private Button itemButton;

    [Header("Điều hướng bằng phím")]
    [SerializeField] private KeyCode navUpKey = KeyCode.UpArrow;
    [SerializeField] private KeyCode navDownKey = KeyCode.DownArrow;
    [SerializeField] private KeyCode confirmKey = KeyCode.Space;
    [SerializeField] private KeyCode confirmKeyAlt = KeyCode.Return;

    [Header("Hiệu ứng highlight")]
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color normalColor = Color.white;

    private Button[] menuButtons;
    private int currentIndex = 0;
    private bool isMenuActive = true;
    private bool isInputLocked = false;

    private void Awake()
    {
        if (combatManager == null)
        {
            combatManager = FindFirstObjectByType<CombatManager>();
        }

        if (menuContainer == null)
        {
            menuContainer = this.gameObject;
        }

        menuButtons = new Button[] { attackButton, skillsButton, guardButton, itemButton };
    }

    private void OnEnable()
    {
        ResetMenuState();
    }

    private void Start()
    {
        if (attackButton != null) attackButton.onClick.AddListener(OnAttackPressed);
        if (skillsButton != null) skillsButton.onClick.AddListener(OnSkillsPressed);
        if (guardButton != null) guardButton.onClick.AddListener(OnGuardPressed);
        if (itemButton != null) itemButton.onClick.AddListener(OnItemPressed);

        if (combatManager != null)
        {
            combatManager.OnCommandMenuVisibility.AddListener(SetMenuActive);
        }

        ResetMenuState();
    }

    private void OnDestroy()
    {
        if (attackButton != null) attackButton.onClick.RemoveListener(OnAttackPressed);
        if (skillsButton != null) skillsButton.onClick.RemoveListener(OnSkillsPressed);
        if (guardButton != null) guardButton.onClick.RemoveListener(OnGuardPressed);
        if (itemButton != null) itemButton.onClick.RemoveListener(OnItemPressed);

        if (combatManager != null)
        {
            combatManager.OnCommandMenuVisibility.RemoveListener(SetMenuActive);
        }
    }

    private void SetMenuActive(bool isVisible)
    {
        isMenuActive = isVisible;

        if (menuContainer != null)
        {
            menuContainer.SetActive(isVisible);
        }

        if (isVisible)
        {
            ResetMenuState();
        }
    }

    private void ResetMenuState()
    {
        currentIndex = 0;
        StartCoroutine(LockInputBriefly());
        UpdateMenuDisplay();
    }

    private IEnumerator LockInputBriefly()
    {
        isInputLocked = true;
        yield return null;
        isInputLocked = false;
    }

    private void Update()
    {
        if (!isMenuActive || isInputLocked || menuButtons == null || menuButtons.Length == 0) return;

        if (Input.GetKeyDown(navUpKey) || Input.GetKeyDown(KeyCode.W))
        {
            currentIndex--;
            if (currentIndex < 0) currentIndex = menuButtons.Length - 1;
            UpdateMenuDisplay();
        }
        else if (Input.GetKeyDown(navDownKey) || Input.GetKeyDown(KeyCode.S))
        {
            currentIndex++;
            if (currentIndex >= menuButtons.Length) currentIndex = 0;
            UpdateMenuDisplay();
        }

        if (Input.GetKeyDown(confirmKey) || Input.GetKeyDown(confirmKeyAlt))
        {
            if (menuButtons[currentIndex] != null && menuButtons[currentIndex].interactable)
            {
                menuButtons[currentIndex].onClick.Invoke();
            }
        }
    }

    private void UpdateMenuDisplay()
    {
        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (menuButtons[i] == null) continue;

            TMP_Text tmpText = menuButtons[i].GetComponentInChildren<TMP_Text>();
            if (tmpText != null)
            {
                tmpText.color = (i == currentIndex) ? selectedColor : normalColor;
            }
        }
    }

    // Đã thay đổi cách gọi hàm để khắc phục lỗi gạch đỏ
    private void OnAttackPressed() { if (combatManager != null) combatManager.OnCommandAttack(); }
    private void OnSkillsPressed() { if (combatManager != null) combatManager.OnCommandSkills(); }
    private void OnGuardPressed() { if (combatManager != null) combatManager.OnCommandGuard(); }
    private void OnItemPressed() { if (combatManager != null) combatManager.OnCommandItem(); }
}