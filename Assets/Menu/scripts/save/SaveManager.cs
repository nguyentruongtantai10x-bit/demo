using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    public const int MAX_SLOTS = 4;

    private SaveSlot[] slots;

    private SaveData pendingLoadData;

    private int currentSlot = -1;

    private int lastPlayedSlot = -1;

    private int saveCounter = 0;

    private string SaveFolder =>
        Path.Combine(
            Application.persistentDataPath,
            "Saves"
        );

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        InitializeSlots();

        LoadAllSaves();
    }

    private void InitializeSlots()
    {
        slots = new SaveSlot[MAX_SLOTS];

        for (int i = 0; i < MAX_SLOTS; i++)
        {
            slots[i] = new SaveSlot(i + 1);
        }
    }

    private void LoadAllSaves()
    {
        if (!Directory.Exists(SaveFolder))
        {
            return;
        }

        int highestOrder = 0;

        for (int slot = 1; slot <= MAX_SLOTS; slot++)
        {
            string path = GetSavePath(slot);

            if (!File.Exists(path))
                continue;

            try
            {
                string json =
                    File.ReadAllText(path);

                SaveData data =
                    JsonUtility.FromJson<SaveData>(json);

                if (data == null)
                    continue;

                if (!data.hasData)
                    continue;

                slots[slot - 1].saveData = data;

                if (data.saveOrder > highestOrder)
                {
                    highestOrder = data.saveOrder;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError(
                    $"Lỗi đọc Save {slot}: {e.Message}"
                );
            }
        }

        saveCounter = highestOrder;
    }

    private string GetSavePath(int slot)
    {
        return Path.Combine(
            SaveFolder,
            $"Save{slot}.json"
        );
    }

    private bool IsValidSlot(int slot)
    {
        return slot >= 1 &&
               slot <= MAX_SLOTS;
    }

    public int GetNextSaveSlot()
    {
        for (int slot = 1; slot <= MAX_SLOTS; slot++)
        {
            if (!HasSave(slot))
            {
                Debug.Log(
                    $"Slot trống tiếp theo: Save {slot}"
                );

                return slot;
            }
        }

        int oldestSlot = 1;

        int oldestOrder =
            slots[0].saveData.saveOrder;

        for (int slot = 2; slot <= MAX_SLOTS; slot++)
        {
            int order =
                slots[slot - 1]
                    .saveData
                    .saveOrder;

            if (order < oldestOrder)
            {
                oldestOrder = order;
                oldestSlot = slot;
            }
        }

        Debug.Log(
            $"Tất cả Save đầy. Ghi đè Save {oldestSlot}"
        );

        return oldestSlot;
    }

    public void Save(int slot)
    {
        if (!IsValidSlot(slot))
        {
            Debug.LogError(
                $"Save slot không hợp lệ: {slot}"
            );

            return;
        }

        SaveData data =
            slots[slot - 1].saveData;

        if (data == null)
        {
            data = new SaveData();

            slots[slot - 1].saveData =
                data;
        }

        data.hasData = true;

        data.currentScene =
            SceneManager.GetActiveScene().name;

        data.playerName = "Knight";

        data.playerLevel = 1;

        PlayerSave player =
            FindFirstObjectByType<PlayerSave>();

        if (player != null)
        {
            player.SaveToData(data);
        }

        saveCounter++;

        data.saveOrder =
            saveCounter;

        currentSlot = slot;

        lastPlayedSlot = slot;

        SaveToDisk(slot);

        Debug.Log(
            $"SAVE {slot} THÀNH CÔNG"
        );

        Debug.Log(
            $"Scene: {data.currentScene}"
        );

        Debug.Log(
            $"X: {data.playerPosX}"
        );

        Debug.Log(
            $"Y: {data.playerPosY}"
        );
    }

    private void SaveToDisk(int slot)
    {
        if (!IsValidSlot(slot))
            return;

        if (!Directory.Exists(SaveFolder))
        {
            Directory.CreateDirectory(
                SaveFolder
            );
        }

        SaveData data =
            slots[slot - 1].saveData;

        if (data == null)
            return;

        string json =
            JsonUtility.ToJson(
                data,
                true
            );

        File.WriteAllText(
            GetSavePath(slot),
            json
        );
    }

    public SaveData Load(int slot)
    {
        if (!IsValidSlot(slot))
        {
            Debug.LogError(
                $"Save {slot} không hợp lệ."
            );

            return null;
        }

        if (!HasSave(slot))
        {
            Debug.Log(
                $"Save {slot} TRỐNG → Không Load."
            );

            return null;
        }

        SaveData data =
            slots[slot - 1].saveData;

        if (data == null)
        {
            Debug.Log(
                $"Save {slot} DATA NULL → Không Load."
            );

            return null;
        }

        if (!data.hasData)
        {
            Debug.Log(
                $"Save {slot} chưa có dữ liệu → Không Load."
            );

            return null;
        }

        if (string.IsNullOrEmpty(
            data.currentScene))
        {
            Debug.Log(
                $"Save {slot} currentScene RỖNG → Không Load."
            );

            return null;
        }

        currentSlot = slot;

        lastPlayedSlot = slot;

        Debug.Log(
            $"LOAD SAVE {slot}"
        );

        Debug.Log(
            $"Scene: {data.currentScene}"
        );

        Debug.Log(
            $"X: {data.playerPosX}"
        );

        Debug.Log(
            $"Y: {data.playerPosY}"
        );

        return data;
    }

    public SaveData GetSaveData(int slot)
    {
        if (!IsValidSlot(slot))
            return null;

        if (!HasSave(slot))
            return null;

        return slots[slot - 1].saveData;
    }

    public bool HasSave(int slot)
    {
        if (!IsValidSlot(slot))
            return false;

        SaveData data =
            slots[slot - 1].saveData;

        if (data == null)
            return false;

        return data.hasData;
    }

    public bool HasAnySave()
    {
        if (slots == null)
            return false;

        for (int i = 0; i < MAX_SLOTS; i++)
        {
            if (HasSave(i + 1))
            {
                return true;
            }
        }

        return false;
    }

    public void SetPendingLoadData(
        SaveData data)
    {
        if (data == null)
        {
            Debug.LogError(
                "Không thể SetPendingLoadData vì data NULL."
            );

            return;
        }

        pendingLoadData = data;
    }

    public SaveData GetPendingLoadData()
    {
        return pendingLoadData;
    }

    public void ClearPendingLoadData()
    {
        pendingLoadData = null;
    }

    public void Delete(int slot)
    {
        if (!IsValidSlot(slot))
            return;

        slots[slot - 1].saveData =
            null;

        string path =
            GetSavePath(slot);

        if (File.Exists(path))
        {
            File.Delete(path);
        }

        if (currentSlot == slot)
        {
            currentSlot = -1;
        }

        if (lastPlayedSlot == slot)
        {
            lastPlayedSlot = -1;
        }

        Debug.Log(
            $"Đã xóa Save {slot}"
        );
    }

    public void DeleteAllSaves()
    {
        if (slots != null)
        {
            for (int i = 0; i < MAX_SLOTS; i++)
            {
                slots[i].saveData =
                    null;
            }
        }

        if (Directory.Exists(SaveFolder))
        {
            Directory.Delete(
                SaveFolder,
                true
            );
        }

        currentSlot = -1;

        lastPlayedSlot = -1;

        saveCounter = 0;

        pendingLoadData = null;

        Debug.Log(
            "ĐÃ XÓA TOÀN BỘ SAVE"
        );
    }

    private void OnApplicationQuit()
    {
#if UNITY_EDITOR
        DeleteAllSaves();
#endif
    }

    public int CurrentSlot
    {
        get
        {
            return currentSlot;
        }
    }

    public int LastPlayedSlot
    {
        get
        {
            return lastPlayedSlot;
        }
    }
}