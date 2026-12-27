using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameSaveData
{
    public const int STARTING_COINS = 200;

    public int coins;

    public bool tutorialCompleted;
    public int unlockedAreas;

    public List<ChunkSaveData> chunks = new List<ChunkSaveData>();

    public List<InventoryItemSaveData> inventory = new List<InventoryItemSaveData>();

    public List<CropFieldSaveData> cropFields = new List<CropFieldSaveData>();

    public GameSaveData()
    {
        coins = STARTING_COINS;

        tutorialCompleted = false;
        unlockedAreas = 0;
    }
}
