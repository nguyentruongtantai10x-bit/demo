using UnityEngine;

public class CoinFlip : MonoBehaviour
{
    public bool Flip()
    {
        bool result =
            Random.value < 0.5f;

        if (result)
        {
            Debug.Log(
                "NGỬA → SAVE THÀNH CÔNG!"
            );
        }
        else
        {
            Debug.Log(
                "SẤP → SAVE THẤT BẠI!"
            );
        }

        return result;
    }
}