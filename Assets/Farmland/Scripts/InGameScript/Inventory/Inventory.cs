using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory
{
    public event Action<CropType, int> OnCropAmountChanged;

    [SerializeField]
    private List<InventoryItem> items = new List<InventoryItem>();

    public void CropHarvestedCallBack(CropData cropData)
    {
        AddItem(cropData.cropType, 1);
    }

    public void AddItem(CropType cropType, int amount)
    {
        if (amount <= 0)
            return;

        for (int i = 0; i < items.Count; i++)
        {
            InventoryItem item = items[i];
            if (item.cropType == cropType)
            {
                item.amount += amount;
                OnCropAmountChanged?.Invoke(item.cropType, item.amount);
                return;
            }
        }

        items.Add(new InventoryItem(cropType, amount));
        OnCropAmountChanged?.Invoke(cropType, amount);
    }

    public InventoryItem[] GetInventoryItems()
    {
        return items.ToArray();
    }

    public void Clear()
    {
        items.Clear();
    }
}
