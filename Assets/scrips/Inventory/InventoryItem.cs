using System;

[Serializable]
public class InventoryItem
{
    public int id;
    public int quantity;

    public InventoryItem(int id, int qty)
    {
        this.id = id;
        quantity = qty;
    }
}