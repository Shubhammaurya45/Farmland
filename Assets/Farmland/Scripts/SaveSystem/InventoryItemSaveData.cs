using System;

[Serializable]
public class InventoryItemSaveData
{
    public CropType cropType;
    public int amount;

    public InventoryItemSaveData() { }

    public InventoryItemSaveData(CropType cropType, int amount)
    {
        this.cropType = cropType;
        this.amount = amount;
    }
}
