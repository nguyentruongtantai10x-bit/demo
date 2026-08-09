[System.Serializable]
public class SaveSlot
{
    public int slotID;

    public SaveData saveData;

    public bool HasData
    {
        get
        {
            return saveData != null &&
                   saveData.hasData;
        }
    }

    public SaveSlot(int id)
    {
        slotID = id;
        saveData = null;
    }
}