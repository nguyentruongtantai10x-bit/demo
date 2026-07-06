using UnityEngine;
using System.Collections.Generic;

public class DemoInventory : MonoBehaviour
{
    public enum ItemType
    {
        Consumable,
        Weapon,
        Armor,
        Shield,
        Shoes,
        Support
    }

    [System.Serializable]
    public class ItemData
    {
        public string id;
        public string itemName;
        public string description;
        public ItemType itemType;

        [Header("Consumable Effect")]
        public int healHP;
        public int restoreHunger;
        public int restoreSanity;

        [Header("Equipment Stats")]
        public int attackBonus;
        public int defenseBonus;
        public int blockBonus;
        public int speedBonus;
        public int luckBonus;

        public ItemData(
            string id,
            string itemName,
            string description,
            ItemType itemType,
            int healHP,
            int restoreHunger,
            int restoreSanity,
            int attackBonus,
            int defenseBonus,
            int blockBonus,
            int speedBonus,
            int luckBonus
        )
        {
            this.id = id;
            this.itemName = itemName;
            this.description = description;
            this.itemType = itemType;

            this.healHP = healHP;
            this.restoreHunger = restoreHunger;
            this.restoreSanity = restoreSanity;

            this.attackBonus = attackBonus;
            this.defenseBonus = defenseBonus;
            this.blockBonus = blockBonus;
            this.speedBonus = speedBonus;
            this.luckBonus = luckBonus;
        }
    }

    [System.Serializable]
    public class InventorySlot
    {
        public ItemData item;
        public int quantity;

        public InventorySlot(ItemData item, int quantity)
        {
            this.item = item;
            this.quantity = quantity;
        }
    }

    [Header("Player Stats")]
    public int playerHP = 100;
    public int hunger = 100;
    public int sanity = 100;

    [Header("Inventory")]
    public List<InventorySlot> inventory = new List<InventorySlot>();

    [Header("Equipment")]
    public ItemData equippedWeapon;
    public ItemData equippedArmor;
    public ItemData equippedShield;
    public ItemData equippedShoes;
    public ItemData equippedSupport;

    private Dictionary<string, ItemData> itemDatabase = new Dictionary<string, ItemData>();

    void Start()
    {
        CreateItemDatabase();
        AddAllItemsForDemo();

        PrintInventory();
        PrintEquipment();
    }

    void Update()
    {
        // Test nhanh trong Unity
        if (Input.GetKeyDown(KeyCode.I))
        {
            PrintInventory();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            UseItem("small_potion");
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            UseItem("bread");
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            UseItem("rusty_sword");
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            UseItem("leather_armor");
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            PrintEquipment();
        }
    }

    void CreateItemDatabase()
    {
        // =========================
        // 30 ITEM TIÊU HAO
        // =========================

        AddToDatabase(new ItemData(
            "small_potion",
            "Bình Máu Nhỏ",
            "Hồi một ít máu.",
            ItemType.Consumable,
            20, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "big_potion",
            "Bình Máu Lớn",
            "Hồi nhiều máu.",
            ItemType.Consumable,
            50, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "old_bandage",
            "Băng Vải Cũ",
            "Cầm máu và hồi nhẹ HP.",
            ItemType.Consumable,
            15, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "herb_leaf",
            "Lá Thuốc",
            "Lá cây có mùi hăng, hồi nhẹ máu.",
            ItemType.Consumable,
            10, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "red_herb_mix",
            "Hỗn Hợp Thảo Dược Đỏ",
            "Hồi máu khá tốt.",
            ItemType.Consumable,
            30, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "bread",
            "Bánh Mì Khô",
            "Ăn để giảm đói.",
            ItemType.Consumable,
            0, 25, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "dried_meat",
            "Thịt Khô",
            "No lâu hơn bánh mì.",
            ItemType.Consumable,
            0, 40, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "rotten_meat",
            "Thịt Ôi",
            "Ăn được, nhưng khá đáng ngờ.",
            ItemType.Consumable,
            -10, 25, -5,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "clean_water",
            "Nước Sạch",
            "Giúp tỉnh táo hơn một chút.",
            ItemType.Consumable,
            0, 10, 5,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "dirty_water",
            "Nước Bẩn",
            "Không nên uống, nhưng đôi khi không còn lựa chọn.",
            ItemType.Consumable,
            -5, 10, -5,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "sanity_pill",
            "Thuốc Ổn Định Tinh Thần",
            "Hồi sanity.",
            ItemType.Consumable,
            0, 0, 30,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "mind_candle",
            "Nến Tâm Trí",
            "Ánh nến giúp đầu óc bớt hỗn loạn.",
            ItemType.Consumable,
            0, 0, 20,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "bitter_tea",
            "Trà Đắng",
            "Hồi một ít sanity và giảm đói nhẹ.",
            ItemType.Consumable,
            0, 10, 15,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "antidote",
            "Thuốc Giải Độc",
            "Dùng để giải độc trong bản mở rộng.",
            ItemType.Consumable,
            5, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "painkiller",
            "Thuốc Giảm Đau",
            "Hồi máu và sanity nhẹ.",
            ItemType.Consumable,
            10, 0, 10,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "emergency_ration",
            "Khẩu Phần Khẩn Cấp",
            "Đồ ăn dự trữ trong hầm ngục.",
            ItemType.Consumable,
            0, 60, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "cooked_rat",
            "Chuột Nướng",
            "Không ngon, nhưng sống sót quan trọng hơn.",
            ItemType.Consumable,
            0, 35, -5,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "stale_cheese",
            "Phô Mai Cũ",
            "Giảm đói nhẹ.",
            ItemType.Consumable,
            0, 20, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "strange_mushroom",
            "Nấm Lạ",
            "Có thể hồi phục, nhưng làm tinh thần bất ổn.",
            ItemType.Consumable,
            25, 15, -15,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "holy_water",
            "Nước Thánh",
            "Hồi sanity tốt.",
            ItemType.Consumable,
            0, 0, 40,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "blood_vial",
            "Lọ Máu",
            "Hồi máu nhưng giảm sanity.",
            ItemType.Consumable,
            35, 0, -20,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "smoke_bomb",
            "Bom Khói",
            "Dùng để thoát hiểm trong bản mở rộng.",
            ItemType.Consumable,
            0, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "throwing_stone",
            "Đá Ném",
            "Vật nhỏ có thể ném để gây chú ý.",
            ItemType.Consumable,
            0, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "rope",
            "Dây Thừng",
            "Dùng để vượt địa hình trong bản mở rộng.",
            ItemType.Consumable,
            0, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "lockpick",
            "Móc Khóa",
            "Dùng để mở khóa trong bản mở rộng.",
            ItemType.Consumable,
            0, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "stamina_bean",
            "Đậu Tăng Lực",
            "Ăn vào thấy người nhẹ hơn.",
            ItemType.Consumable,
            0, 15, 5,
            0, 0, 0, 5, 0
        ));

        AddToDatabase(new ItemData(
            "curse_salt",
            "Muối Trừ Tà",
            "Dùng với quái vật trong bản mở rộng.",
            ItemType.Consumable,
            0, 0, 10,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "iron_nail",
            "Đinh Sắt",
            "Vật phẩm nhỏ dùng cho bẫy hoặc nghi thức.",
            ItemType.Consumable,
            0, 0, 0,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "plague_cure",
            "Thuốc Chữa Dịch",
            "Một lọ thuốc hiếm trong hầm ngục.",
            ItemType.Consumable,
            20, 0, 20,
            0, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "black_soup",
            "Súp Đen",
            "Hồi đói mạnh nhưng làm tinh thần nặng nề.",
            ItemType.Consumable,
            0, 70, -25,
            0, 0, 0, 0, 0
        ));

        // =========================
        // 4 VŨ KHÍ
        // =========================

        AddToDatabase(new ItemData(
            "rusty_sword",
            "Kiếm Rỉ Sét",
            "Một thanh kiếm cũ, vẫn còn dùng được.",
            ItemType.Weapon,
            0, 0, 0,
            10, 0, 0, 0, 0
        ));

        AddToDatabase(new ItemData(
            "old_dagger",
            "Dao Găm Cũ",
            "Nhanh, nhẹ, sát thương thấp.",
            ItemType.Weapon,
            0, 0, 0,
            6, 0, 0, 2, 0
        ));

        AddToDatabase(new ItemData(
            "iron_axe",
            "Rìu Sắt",
            "Nặng nhưng sát thương cao.",
            ItemType.Weapon,
            0, 0, 0,
            16, 0, 0, -1, 0
        ));

        AddToDatabase(new ItemData(
            "ritual_spear",
            "Giáo Nghi Lễ",
            "Vũ khí dài dùng trong nghi thức cổ.",
            ItemType.Weapon,
            0, 0, 0,
            13, 0, 0, 1, 1
        ));

        // =========================
        // 3 GIÁP
        // =========================

        AddToDatabase(new ItemData(
            "leather_armor",
            "Giáp Da",
            "Giáp nhẹ, phòng thủ thấp.",
            ItemType.Armor,
            0, 0, 0,
            0, 5, 0, 1, 0
        ));

        AddToDatabase(new ItemData(
            "chainmail",
            "Giáp Xích",
            "Phòng thủ tốt nhưng hơi nặng.",
            ItemType.Armor,
            0, 0, 0,
            0, 10, 0, -1, 0
        ));

        AddToDatabase(new ItemData(
            "bone_armor",
            "Giáp Xương",
            "Giáp kỳ dị làm từ xương quái vật.",
            ItemType.Armor,
            0, 0, 0,
            0, 8, 0, 0, 2
        ));

        // =========================
        // 2 KHIÊN
        // =========================

        AddToDatabase(new ItemData(
            "wooden_shield",
            "Khiên Gỗ",
            "Khiên đơn giản, dễ vỡ nhưng hữu ích.",
            ItemType.Shield,
            0, 0, 0,
            0, 2, 8, 0, 0
        ));

        AddToDatabase(new ItemData(
            "iron_shield",
            "Khiên Sắt",
            "Nặng nhưng chắn đòn tốt.",
            ItemType.Shield,
            0, 0, 0,
            0, 4, 15, -1, 0
        ));

        // =========================
        // 3 GIÀY
        // =========================

        AddToDatabase(new ItemData(
            "cloth_boots",
            "Giày Vải",
            "Giày nhẹ, tăng tốc nhẹ.",
            ItemType.Shoes,
            0, 0, 0,
            0, 0, 0, 2, 0
        ));

        AddToDatabase(new ItemData(
            "hunter_boots",
            "Giày Thợ Săn",
            "Dễ di chuyển trong hầm tối.",
            ItemType.Shoes,
            0, 0, 0,
            0, 1, 0, 4, 1
        ));

        AddToDatabase(new ItemData(
            "iron_greaves",
            "Ủng Sắt",
            "Bảo vệ chân tốt nhưng nặng.",
            ItemType.Shoes,
            0, 0, 0,
            0, 4, 0, -2, 0
        ));

        // =========================
        // 3 VẬT PHẨM HỖ TRỢ
        // =========================

        AddToDatabase(new ItemData(
            "crow_charm",
            "Bùa Lông Quạ",
            "Một lá bùa lạnh như bóng đêm.",
            ItemType.Support,
            0, 0, 0,
            0, 0, 0, 0, 5
        ));

        AddToDatabase(new ItemData(
            "old_lantern",
            "Đèn Lồng Cũ",
            "Giúp người chơi bình tĩnh hơn trong bóng tối.",
            ItemType.Support,
            0, 0, 0,
            0, 0, 0, 0, 2
        ));

        AddToDatabase(new ItemData(
            "ring_of_wound",
            "Nhẫn Vết Thương",
            "Tăng sát thương nhưng mang cảm giác bất an.",
            ItemType.Support,
            0, 0, 0,
            5, 0, 0, 0, -1
        ));
    }

    void AddToDatabase(ItemData item)
    {
        if (itemDatabase.ContainsKey(item.id))
        {
            itemDatabase[item.id] = item;
        }
        else
        {
            itemDatabase.Add(item.id, item);
        }
    }

    void AddAllItemsForDemo()
    {
        foreach (KeyValuePair<string, ItemData> pair in itemDatabase)
        {
            ItemData item = pair.Value;

            if (item.itemType == ItemType.Consumable)
            {
                AddItem(item.id, 3);
            }
            else
            {
                AddItem(item.id, 1);
            }
        }
    }

    public void AddItem(string itemId, int quantity)
    {
        if (!itemDatabase.ContainsKey(itemId))
        {
            Debug.LogWarning("Không tìm thấy item id: " + itemId);
            return;
        }

        ItemData item = itemDatabase[itemId];

        InventorySlot slot = FindSlot(itemId);

        if (slot != null)
        {
            slot.quantity += quantity;
        }
        else
        {
            inventory.Add(new InventorySlot(item, quantity));
        }

        Debug.Log("Đã thêm item: " + item.itemName + " x" + quantity);
    }

    public void UseItem(string itemId)
    {
        InventorySlot slot = FindSlot(itemId);

        if (slot == null)
        {
            Debug.Log("Không có item này trong túi: " + itemId);
            return;
        }

        ItemData item = slot.item;

        if (item.itemType == ItemType.Consumable)
        {
            UseConsumable(slot);
        }
        else
        {
            EquipItem(item);
        }
    }

    void UseConsumable(InventorySlot slot)
    {
        ItemData item = slot.item;

        playerHP += item.healHP;
        hunger += item.restoreHunger;
        sanity += item.restoreSanity;

        playerHP = Mathf.Clamp(playerHP, 0, 100);
        hunger = Mathf.Clamp(hunger, 0, 100);
        sanity = Mathf.Clamp(sanity, 0, 100);

        slot.quantity--;

        Debug.Log("Đã dùng: " + item.itemName);
        Debug.Log("HP: " + playerHP + " | Hunger: " + hunger + " | Sanity: " + sanity);

        if (slot.quantity <= 0)
        {
            inventory.Remove(slot);
        }
    }

    void EquipItem(ItemData item)
    {
        if (item.itemType == ItemType.Weapon)
        {
            equippedWeapon = item;
            Debug.Log("Đã trang bị vũ khí: " + item.itemName);
        }
        else if (item.itemType == ItemType.Armor)
        {
            equippedArmor = item;
            Debug.Log("Đã trang bị giáp: " + item.itemName);
        }
        else if (item.itemType == ItemType.Shield)
        {
            equippedShield = item;
            Debug.Log("Đã trang bị khiên: " + item.itemName);
        }
        else if (item.itemType == ItemType.Shoes)
        {
            equippedShoes = item;
            Debug.Log("Đã trang bị giày: " + item.itemName);
        }
        else if (item.itemType == ItemType.Support)
        {
            equippedSupport = item;
            Debug.Log("Đã trang bị vật phẩm hỗ trợ: " + item.itemName);
        }

        PrintEquipment();
    }

    InventorySlot FindSlot(string itemId)
    {
        foreach (InventorySlot slot in inventory)
        {
            if (slot.item.id == itemId)
            {
                return slot;
            }
        }

        return null;
    }

    public int GetTotalAttack()
    {
        int total = 0;

        if (equippedWeapon != null) total += equippedWeapon.attackBonus;
        if (equippedArmor != null) total += equippedArmor.attackBonus;
        if (equippedShield != null) total += equippedShield.attackBonus;
        if (equippedShoes != null) total += equippedShoes.attackBonus;
        if (equippedSupport != null) total += equippedSupport.attackBonus;

        return total;
    }

    public int GetTotalDefense()
    {
        int total = 0;

        if (equippedWeapon != null) total += equippedWeapon.defenseBonus;
        if (equippedArmor != null) total += equippedArmor.defenseBonus;
        if (equippedShield != null) total += equippedShield.defenseBonus;
        if (equippedShoes != null) total += equippedShoes.defenseBonus;
        if (equippedSupport != null) total += equippedSupport.defenseBonus;

        return total;
    }

    public int GetTotalBlock()
    {
        int total = 0;

        if (equippedWeapon != null) total += equippedWeapon.blockBonus;
        if (equippedArmor != null) total += equippedArmor.blockBonus;
        if (equippedShield != null) total += equippedShield.blockBonus;
        if (equippedShoes != null) total += equippedShoes.blockBonus;
        if (equippedSupport != null) total += equippedSupport.blockBonus;

        return total;
    }

    public int GetTotalSpeed()
    {
        int total = 0;

        if (equippedWeapon != null) total += equippedWeapon.speedBonus;
        if (equippedArmor != null) total += equippedArmor.speedBonus;
        if (equippedShield != null) total += equippedShield.speedBonus;
        if (equippedShoes != null) total += equippedShoes.speedBonus;
        if (equippedSupport != null) total += equippedSupport.speedBonus;

        return total;
    }

    public int GetTotalLuck()
    {
        int total = 0;

        if (equippedWeapon != null) total += equippedWeapon.luckBonus;
        if (equippedArmor != null) total += equippedArmor.luckBonus;
        if (equippedShield != null) total += equippedShield.luckBonus;
        if (equippedShoes != null) total += equippedShoes.luckBonus;
        if (equippedSupport != null) total += equippedSupport.luckBonus;

        return total;
    }

    public void PrintInventory()
    {
        Debug.Log("===== TÚI ĐỒ =====");

        foreach (InventorySlot slot in inventory)
        {
            Debug.Log(
                slot.item.itemName +
                " | Loại: " + slot.item.itemType +
                " | Số lượng: " + slot.quantity
            );
        }
    }

    public void PrintEquipment()
    {
        Debug.Log("===== TRANG BỊ =====");

        Debug.Log("Vũ khí: " + GetEquipmentName(equippedWeapon));
        Debug.Log("Giáp: " + GetEquipmentName(equippedArmor));
        Debug.Log("Khiên: " + GetEquipmentName(equippedShield));
        Debug.Log("Giày: " + GetEquipmentName(equippedShoes));
        Debug.Log("Hỗ trợ: " + GetEquipmentName(equippedSupport));

        Debug.Log(
            "Tổng chỉ số | Attack: " + GetTotalAttack() +
            " | Defense: " + GetTotalDefense() +
            " | Block: " + GetTotalBlock() +
            " | Speed: " + GetTotalSpeed() +
            " | Luck: " + GetTotalLuck()
        );
    }

    string GetEquipmentName(ItemData item)
    {
        if (item == null)
        {
            return "Chưa trang bị";
        }

        return item.itemName;
    }
}