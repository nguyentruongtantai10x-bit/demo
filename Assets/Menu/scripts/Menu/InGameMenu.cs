using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InGameMenu : MonoBehaviour
{
    [Header("Menu UI")]
    [SerializeField] private GameObject menuPanel;

    [Header("Buttons")]
    [SerializeField] private Button menuButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button exitButton;

    [Header("Main Menu")]
    [SerializeField] private string mainMenuScene = "ui";

    private void Awake()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (menuButton != null)
        {
            menuButton.onClick.AddListener(OpenMenu);
        }

        if (continueButton != null)
        {
            continueButton.onClick.AddListener(ContinueGame);
        }

        if (optionsButton != null)
        {
            optionsButton.onClick.AddListener(OpenOptions);
        }

        if (exitButton != null)
        {
            exitButton.onClick.AddListener(ExitToMainMenu);
        }
    }

    private void OnDisable()
    {
        if (menuButton != null)
        {
            menuButton.onClick.RemoveListener(OpenMenu);
        }

        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(ContinueGame);
        }

        if (optionsButton != null)
        {
            optionsButton.onClick.RemoveListener(OpenOptions);
        }

        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(ExitToMainMenu);
        }
    }

    private void OpenMenu()
    {
        if (menuPanel == null)
        {
            Debug.LogError(
                "InGameMenu: Chưa gán Menu Panel!"
            );

            return;
        }

        menuPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("In-Game Menu: Mở");
    }

    private void ContinueGame()
    {
        if (menuPanel == null)
            return;

        menuPanel.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("In-Game Menu: Continue");
    }

    private void OpenOptions()
    {
        Debug.Log(
            "In-Game Menu: Options - sẽ kết nối sau"
        );
    }

    private void ExitToMainMenu()
    {
        Time.timeScale = 1f;

        if (string.IsNullOrEmpty(mainMenuScene))
        {
            Debug.LogError(
                "InGameMenu: Chưa nhập tên Main Menu Scene!"
            );

            return;
        }

        Debug.Log(
            "In-Game Menu: Về Main Menu"
        );

        SceneManager.LoadScene(
            mainMenuScene
        );
    }
}