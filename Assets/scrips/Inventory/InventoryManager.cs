using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public GameObject InventoryMenu;

    private bool menuActivated;

    void Start()
    {
        InventoryMenu.SetActive(false);
        menuActivated = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            if (menuActivated)
            {
                InventoryMenu.SetActive(false);
                menuActivated = false;
            }
            else
            {
                InventoryMenu.SetActive(true);
                menuActivated = true;
            }
        }
    }
}