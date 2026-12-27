using System;

[Serializable]
public class ChunkSaveData
{
    public int chunkID;
    public int currentPrice;
    public bool isUnlocked;

    public ChunkSaveData() { }

    public ChunkSaveData(int id, int price, bool unlocked)
    {
        chunkID = id;
        currentPrice = price;
        isUnlocked = unlocked;
    }
}
