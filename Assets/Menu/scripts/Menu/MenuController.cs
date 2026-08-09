using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuController : MonoBehaviour
{
    private Button startButton;
    private Button continueButton;
    private Button optionsButton;
    private Button exitButton;
    private Button backButton;

    private VisualElement background;
    private VisualElement continuePanel;

    private void OnEnable()
    {
        var document =
            GetComponent<UIDocument>();

        if (document == null)
        {
            Debug.LogError(
                "MenuController: Không tìm thấy UIDocument!"
            );

            return;
        }

        var root =
            document.rootVisualElement;

        background =
            root.Q<VisualElement>("Background");

        continuePanel =
            root.Q<VisualElement>("ContinuePanel");

        startButton =
            root.Q<Button>("start");

        continueButton =
            root.Q<Button>("continue");

        optionsButton =
            root.Q<Button>("options");

        exitButton =
            root.Q<Button>("exit");

        backButton =
            root.Q<Button>("back");

        if (startButton != null)
        {
            startButton.clicked +=
                StartGame;
        }

        if (continueButton != null)
        {
            continueButton.clicked +=
                ShowContinuePanel;
        }

        if (optionsButton != null)
        {
            optionsButton.clicked +=
                OpenOptions;
        }

        if (exitButton != null)
        {
            exitButton.clicked +=
                ExitGame;
        }

        if (backButton != null)
        {
            backButton.clicked +=
                ShowMainMenu;
        }

        ShowMainMenu();

        UpdateContinueButton();
    }

    private void OnDisable()
    {
        if (startButton != null)
        {
            startButton.clicked -=
                StartGame;
        }

        if (continueButton != null)
        {
            continueButton.clicked -=
                ShowContinuePanel;
        }

        if (optionsButton != null)
        {
            optionsButton.clicked -=
                OpenOptions;
        }

        if (exitButton != null)
        {
            exitButton.clicked -=
                ExitGame;
        }

        if (backButton != null)
        {
            backButton.clicked -=
                ShowMainMenu;
        }
    }

    private void StartGame()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "MenuController: SaveManager.Instance NULL!"
            );

            return;
        }

        Time.timeScale = 1f;

        Debug.Log(
            "Start Game → A.Map"
        );

        SceneManager.LoadScene(
            "A.Map"
        );
    }

    private void ShowMainMenu()
    {
        if (background != null)
        {
            background.style.display =
                DisplayStyle.Flex;
        }

        if (continuePanel != null)
        {
            continuePanel.style.display =
                DisplayStyle.None;
        }

        UpdateContinueButton();
    }

    private void ShowContinuePanel()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "MenuController: SaveManager.Instance NULL!"
            );

            return;
        }

        if (!SaveManager.Instance.HasAnySave())
        {
            Debug.Log(
                "Continue: Chưa có Save nào."
            );

            UpdateContinueButton();

            return;
        }

        if (background != null)
        {
            background.style.display =
                DisplayStyle.None;
        }

        if (continuePanel != null)
        {
            continuePanel.style.display =
                DisplayStyle.Flex;
        }

        Debug.Log(
            "Mở Continue Panel"
        );
    }

    private void OpenOptions()
    {
        Debug.Log(
            "Open Options"
        );
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void UpdateContinueButton()
    {
        if (continueButton == null)
            return;

        bool hasSave =
            SaveManager.Instance != null &&
            SaveManager.Instance.HasAnySave();

        continueButton.SetEnabled(
            hasSave
        );

        if (hasSave)
        {
            Debug.Log(
                "Continue: CÓ SAVE"
            );
        }
        else
        {
            Debug.Log(
                "Continue: CHƯA CÓ SAVE"
            );
        }
    }
}