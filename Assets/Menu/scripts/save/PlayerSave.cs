using UnityEngine;

public class PlayerSave : MonoBehaviour
{
    public void SaveToData(
        SaveData data)
    {
        if (data == null)
            return;

        data.playerPosX =
            transform.position.x;

        data.playerPosY =
            transform.position.y;
    }

    public void LoadFromData(
        SaveData data)
    {
        if (data == null)
            return;

        transform.position =
            new Vector3(
                data.playerPosX,
                data.playerPosY,
                transform.position.z
            );

        Rigidbody2D rb =
            GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position =
                new Vector2(
                    data.playerPosX,
                    data.playerPosY
                );

            rb.linearVelocity =
                Vector2.zero;
        }
    }
}