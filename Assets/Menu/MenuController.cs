using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        Button startButton = root.Q<Button>("play");

        if (startButton != null)
            startButton.clicked += StartGame;
    }

    private void StartGame()
    {
        SceneManager.LoadScene("A.Map");
    }
}