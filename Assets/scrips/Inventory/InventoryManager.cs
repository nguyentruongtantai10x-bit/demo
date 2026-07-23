using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Header("Inventory UI")]
    [SerializeField] private GameObject inventoryMenu;

    [SerializeField] private Transform inventoryPanel;

    [SerializeField] private GameObject inventorySlotPrefab;

    [Header("Reference")]
    [SerializeField] private PlayerInventory playerInventory;

    private bool menuActivated;

    private readonly List<GameObject> spawnedSlots = new();

    private void Awake()
    {
        if (playerInventory == null)
        {
            Debug.LogError("PlayerInventory chưa được gán trong Inspector!");
        }
    }

    private void Start()
    {
        inventoryMenu.SetActive(false);

        PlayerInventory.OnInventoryChanged += RefreshUI;
    }

    private void OnDestroy()
    {
        PlayerInventory.OnInventoryChanged -= RefreshUI;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            menuActivated = !menuActivated;

            inventoryMenu.SetActive(menuActivated);

            if (menuActivated)
                RefreshUI();
        }
    }

    private void RefreshUI()
    {
        foreach (GameObject obj in spawnedSlots)
            Destroy(obj);

        spawnedSlots.Clear();

        foreach (InventoryItem item in playerInventory.Items)
        {
            ItemData data = playerInventory.GetItemDataById(item.id);

            if (data == null)
                continue;

            GameObject slotObj = Instantiate(
                inventorySlotPrefab,
                inventoryPanel);

            InventorySlot slot = slotObj.GetComponent<InventorySlot>();

            slot.Setup(data, item.quantity);

            spawnedSlots.Add(slotObj);
        }
    }
}