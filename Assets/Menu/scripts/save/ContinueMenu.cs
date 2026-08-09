using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class ContinueMenu : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    private VisualElement root;

    private VisualElement continuePanel;

    private VisualElement background;

    private Button saveSlot1;
    private Button saveSlot2;
    private Button saveSlot3;
    private Button saveSlot4;

    private Button backButton;

    private void Awake()
    {
        root =
            uiDocument.rootVisualElement;

        continuePanel =
            root.Q<VisualElement>(
                "ContinuePanel"
            );

        background =
            root.Q<VisualElement>(
                "Background"
            );

        saveSlot1 =
            root.Q<Button>(
                "save-slot-1"
            );

        saveSlot2 =
            root.Q<Button>(
                "save-slot-2"
            );

        saveSlot3 =
            root.Q<Button>(
                "save-slot-3"
            );

        saveSlot4 =
            root.Q<Button>(
                "save-slot-4"
            );

        backButton =
            root.Q<Button>(
                "back"
            );

        if (saveSlot1 != null)
        {
            saveSlot1.clicked +=
                () => SelectSave(1);
        }

        if (saveSlot2 != null)
        {
            saveSlot2.clicked +=
                () => SelectSave(2);
        }

        if (saveSlot3 != null)
        {
            saveSlot3.clicked +=
                () => SelectSave(3);
        }

        if (saveSlot4 != null)
        {
            saveSlot4.clicked +=
                () => SelectSave(4);
        }

        if (backButton != null)
        {
            backButton.clicked +=
                BackToMainMenu;
        }

        HideContinue();
    }

    public void ShowContinue()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "ContinueMenu: SaveManager NULL!"
            );

            return;
        }

        if (!SaveManager.Instance.HasAnySave())
        {
            Debug.Log(
                "Continue: Chưa có Save nào → Không mở Continue."
            );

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

        RefreshSlots();
    }

    public void HideContinue()
    {
        if (continuePanel != null)
        {
            continuePanel.style.display =
                DisplayStyle.None;
        }

        if (background != null)
        {
            background.style.display =
                DisplayStyle.Flex;
        }
    }

    private void BackToMainMenu()
    {
        Debug.Log(
            "Back → Main Menu"
        );

        HideContinue();
    }

    private void RefreshSlots()
    {
        RefreshSlot(
            1,
            saveSlot1
        );

        RefreshSlot(
            2,
            saveSlot2
        );

        RefreshSlot(
            3,
            saveSlot3
        );

        RefreshSlot(
            4,
            saveSlot4
        );
    }

    private void RefreshSlot(
        int slot,
        Button button)
    {
        if (button == null)
        {
            Debug.LogError(
                $"Save {slot}: Button NULL!"
            );

            return;
        }

        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "SaveManager.Instance NULL!"
            );

            return;
        }

        bool hasSave =
            SaveManager.Instance.HasSave(slot);

        if (!hasSave)
        {
            Debug.Log(
                $"Save {slot}: TRỐNG"
            );

            button.SetEnabled(false);

            return;
        }

        Debug.Log(
            $"Save {slot}: CÓ DỮ LIỆU"
        );

        button.SetEnabled(true);
    }

    private void SelectSave(int slot)
    {
        Debug.Log(
            $"Nhấn Save {slot}"
        );

        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "SaveManager.Instance NULL!"
            );

            return;
        }

        if (!SaveManager.Instance.HasSave(slot))
        {
            Debug.Log(
                $"Save {slot}: TRỐNG → Không làm gì."
            );

            return;
        }

        SaveData data =
            SaveManager.Instance.Load(slot);

        if (data == null)
        {
            Debug.Log(
                $"Save {slot}: DATA NULL → Không Load."
            );

            return;
        }

        if (!data.hasData)
        {
            Debug.Log(
                $"Save {slot}: chưa có dữ liệu."
            );

            return;
        }

        if (string.IsNullOrEmpty(
            data.currentScene))
        {
            Debug.Log(
                $"Save {slot}: currentScene RỖNG."
            );

            return;
        }

        SaveManager.Instance
            .SetPendingLoadData(data);

        Time.timeScale = 1f;

        Debug.Log(
            $"Đang Load Save {slot}"
        );

        SceneManager.LoadScene(
            data.currentScene
        );
    }
}