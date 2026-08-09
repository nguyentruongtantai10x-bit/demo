using UnityEngine;

public class Bed : MonoBehaviour
{
    private bool canSleep = true;

    public void Interact()
    {
        if (!canSleep)
        {
            Debug.Log(
                $"{gameObject.name}: Bed đang được sử dụng."
            );

            return;
        }

        if (SleepMenu.Instance == null)
        {
            Debug.LogError(
                "Bed: SleepMenu.Instance NULL!"
            );

            return;
        }

        Debug.Log(
            $"Tương tác với giường: {gameObject.name}"
        );

        SleepMenu.Instance.Open(this);
    }

    public void DisableSleep()
    {
        canSleep = false;
    }

    public void EnableSleep()
    {
        canSleep = true;
    }

    public bool CanSleep
    {
        get
        {
            return canSleep;
        }
    }
}