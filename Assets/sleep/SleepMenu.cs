using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SleepMenu : MonoBehaviour
{
    public static SleepMenu Instance { get; private set; }

    [SerializeField] private GameObject panel;

    [SerializeField] private CoinFlip coinFlip;

    private Bed currentBed;

    private bool isSleeping;

    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);

            return;
        }

        Instance = this;
    }

    public void Open(Bed bed)
    {
        if (bed == null)
        {
            Debug.LogError(
                "SleepMenu: Bed NULL!"
            );

            return;
        }

        if (isSleeping)
            return;

        currentBed = bed;

        panel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Close()
    {
        panel.SetActive(false);

        currentBed = null;

        isSleeping = false;

        Time.timeScale = 1f;
    }

    public void Sleep()
    {
        if (currentBed == null)
        {
            Debug.LogError(
                "SleepMenu: currentBed NULL!"
            );

            return;
        }

        if (coinFlip == null)
        {
            Debug.LogError(
                "SleepMenu: CoinFlip NULL!"
            );

            return;
        }

        if (isSleeping)
            return;

        isSleeping = true;

        bool success =
            coinFlip.Flip();

        if (success)
        {
            StartCoroutine(
                SuccessfulSave()
            );
        }
        else
        {
            StartCoroutine(
                FailedSave()
            );
        }
    }

    private IEnumerator SuccessfulSave()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "SaveManager.Instance NULL!"
            );

            Close();

            yield break;
        }

        int slot =
            SaveManager.Instance
                .GetNextSaveSlot();

        Debug.Log(
            $"Chuẩn bị lưu vào Save {slot}"
        );

        Time.timeScale = 1f;

        panel.SetActive(false);

        SaveManager.Instance.Save(slot);

        currentBed = null;

        isSleeping = false;

        yield return null;

        SceneManager.LoadScene(
            "ui"
        );
    }

    private IEnumerator FailedSave()
    {
        panel.SetActive(false);

        Time.timeScale = 1f;

        currentBed = null;

        yield return new WaitForSeconds(5f);

        isSleeping = false;
    }

    public void Cancel()
    {
        if (isSleeping)
            return;

        Debug.Log(
            "Player chose NO"
        );

        Close();
    }

    public Bed CurrentBed
    {
        get
        {
            return currentBed;
        }
    }
}