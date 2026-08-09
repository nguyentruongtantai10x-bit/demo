using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    private void Start()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError(
                "PlayerSpawner: SaveManager NULL!"
            );

            return;
        }

        SaveData data =
            SaveManager.Instance
                .GetPendingLoadData();

        if (data == null)
        {
            Debug.Log(
                "PlayerSpawner: Không có Save cần Load."
            );

            return;
        }

        PlayerSave player =
            FindFirstObjectByType<PlayerSave>();

        if (player == null)
        {
            Debug.LogError(
                "PlayerSpawner: Không tìm thấy PlayerSave!"
            );

            return;
        }

        Debug.Log(
            $"Đặt Player về X={data.playerPosX}, Y={data.playerPosY}"
        );

        player.LoadFromData(data);

        SaveManager.Instance
            .ClearPendingLoadData();
    }
}