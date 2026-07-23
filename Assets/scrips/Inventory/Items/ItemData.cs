using UnityEngine;

public enum ItemCategory
{
    Weapon,
    Equipment,
    Consumable,
    QuestItem,
    SpecialItem,
    Collectible
}

public enum EquipmentSlot
{
    None,
    MainHand,
    LeftHand,
    Head,
    Body,
    Hands,
    Feet
}

public enum DamageType
{
    None,
    Physical,
    Magical
}

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "Item System/Item Data"
)]
public class ItemData : ScriptableObject
{
    [Header("Basic Information")]
    public int id;

    public string itemName;

    [TextArea(3, 6)]
    public string description;

    public Sprite icon;

    [Header("Item Classification")]
    public ItemCategory category;

    public EquipmentSlot equipmentSlot = EquipmentSlot.None;

    [Header("Inventory")]
    public bool isStackable;

    [Min(1)]
    public int maxStack = 1;

    public bool isConsumable;

    [Header("Weapon Statistics")]
    public DamageType damageType = DamageType.None;

    public int physicalDamage;
    public int magicalDamage;

    [Range(-100f, 100f)]
    public float accuracyModifier;

    [Range(0f, 100f)]
    public float criticalChance;

    [Range(0f, 100f)]
    public float dismemberChance;

    [Header("Armor Statistics")]
    [Range(0f, 100f)]
    public float damageReduction;

    [Range(0f, 100f)]
    public float headDamageReduction;

    [Range(0f, 100f)]
    public float torsoDamageReduction;

    [Range(0f, 100f)]
    public float trapDamageReduction;

    [Header("Recovery Statistics")]
    public int healAmount;
    public int mindRecovery;
    public int hungerRecovery;

    [Header("Special Conditions")]
    public bool canStopBleeding;
    public bool canTreatPoison;
    public bool canAmputate;
    public bool canUnlockChest;
    public bool canUnlockDoor;
    public bool canCreateCampfire;
    public bool canIncreaseVision;
    public bool canCreateNoise;

    [Header("Duration")]
    public float effectDuration;
}