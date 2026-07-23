using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] public Text itemNameText;
    [SerializeField] public Text quantityText;
    [SerializeField] public Image icon;

    private ItemData data;
    private int quantity;

    public void Setup(ItemData itemData, int qty)
    {
        data = itemData;
        quantity = qty;

        itemNameText.text = data.itemName;

        quantityText.text = quantity > 1
            ? quantity.ToString()
            : "";

        icon.sprite = data.icon;
    }
}