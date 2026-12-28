using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    private Inventory inventory;
    private InventoryDisplay inventoryDisplay;

    private void Awake()
    {
        inventory = new Inventory();
    }

    private void Start()
    {
        LoadInventory();
        ConfigureInventoryDisplay();

        CropTile.onCropHarvest += CropHarvestCallBack;
        Tree.onFruitHarvest += CropHarvestCallBack;
    }

    private void OnDestroy()
    {
        if (inventoryDisplay != null && inventory != null)
            inventoryDisplay.UnsubscribeFromInventory(inventory);

        CropTile.onCropHarvest -= CropHarvestCallBack;
        Tree.onFruitHarvest -= CropHarvestCallBack;
    }

    private void ConfigureInventoryDisplay()
    {
        inventoryDisplay = GetComponent<InventoryDisplay>();
        inventoryDisplay.SetCropDisplay(inventory);
        inventoryDisplay.SubscribeToInventory(inventory);
    }

    public void ClearInventory()
    {
        inventory.Clear();
        inventoryDisplay.SetCropDisplay(inventory);
        SaveInventory();
    }

    private void CropHarvestCallBack(CropData cropData)
    {
        inventory.CropHarvestedCallBack(cropData);
        SaveInventory();
    }

    public Inventory GetInventory()
    {
        return inventory;
    }

    private void LoadInventory()
    {
        SaveManager saveManager = GetSaveManager();

        if (saveManager == null || saveManager.gameData == null)
            return;

        if (saveManager.gameData.inventory == null)
            saveManager.gameData.inventory = new List<InventoryItemSaveData>();

        inventory.Clear();

        foreach (InventoryItemSaveData item in saveManager.gameData.inventory)
        {
            if (item != null)
                inventory.AddItem(item.cropType, item.amount);
        }
    }

    private void SaveInventory()
    {
        SaveManager saveManager = GetSaveManager();

        if (saveManager == null || saveManager.gameData == null)
            return;

        if (saveManager.gameData.inventory == null)
            saveManager.gameData.inventory = new List<InventoryItemSaveData>();

        List<InventoryItemSaveData> savedItems = saveManager.gameData.inventory;
        savedItems.Clear();

        InventoryItem[] items = inventory.GetInventoryItems();

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].amount > 0)
                savedItems.Add(new InventoryItemSaveData(items[i].cropType, items[i].amount));
        }

        saveManager.RequestSave();
    }

    private SaveManager GetSaveManager()
    {
        return SaveManager.Instance != null
            ? SaveManager.Instance
            : FindFirstObjectByType<SaveManager>();
    }
}
