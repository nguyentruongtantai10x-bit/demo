using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static System.Action OnInventoryChanged;

    [SerializeField]
    private List<InventoryItem> items = new();

    [SerializeField]
    private List<ItemData> itemDatabase = new();

    public IReadOnlyList<InventoryItem> Items => items;

    public void AddItem(ItemData data, int amount = 1)
    {
        if (data == null)
            return;

        if (data.isStackable)
        {
            InventoryItem existing = items.Find(i => i.id == data.id);

            if (existing != null)
            {
                existing.quantity = Mathf.Min(existing.quantity + amount, data.maxStack);
            }
            else
            {
                items.Add(new InventoryItem(data.id, Mathf.Min(amount, data.maxStack)));
            }
        }
        else
        {
            for (int i = 0; i < amount; i++)
            {
                items.Add(new InventoryItem(data.id, 1));
            }
        }

        OnInventoryChanged?.Invoke();
    }

    public bool RemoveItem(int id, int amount = 1)
    {
        InventoryItem item = items.Find(i => i.id == id);

        if (item == null)
            return false;

        item.quantity -= amount;

        if (item.quantity <= 0)
            items.Remove(item);

        OnInventoryChanged?.Invoke();

        return true;
    }

    public bool HasItem(int id, int amount = 1)
    {
        InventoryItem item = items.Find(i => i.id == id);

        return item != null && item.quantity >= amount;
    }

    public ItemData GetItemDataById(int id)
    {
        return itemDatabase.Find(d => d.id == id);
    }

    public void ClearInventory()
    {
        items.Clear();
        OnInventoryChanged?.Invoke();
    }
}