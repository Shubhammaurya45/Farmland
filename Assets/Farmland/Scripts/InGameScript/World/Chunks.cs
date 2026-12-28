using System;
using TMPro;
using UnityEngine;

public class Chunks : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField]
    private GameObject lockedElement;

    [SerializeField]
    private GameObject unlockedElement;

    [SerializeField]
    private TextMeshProUGUI chunksPriceText;
    private ChunkWalls chunkWalls;

    [Header("Chunk Setting")]
    [SerializeField]
    private int chunkID;

    [SerializeField]
    private int initialPrice;

    private int currentPrice;
    public bool chunkUnlocked = false;

    public static Action onChunkUnlock;

    private void Awake()
    {
        chunkWalls = GetComponent<ChunkWalls>();
    }

    public void Initialize(int loadPrice)
    {
        currentPrice = loadPrice;
        SetChunkPriceUI(loadPrice);
        if (currentPrice <= 0 || chunkUnlocked)
        {
            DisplayUnlockElement();
            chunkUnlocked = true;
        }
    }

    public void UpdateWalls(int configuration)
    {
        if (chunkWalls == null)
            chunkWalls = GetComponent<ChunkWalls>();

        if (chunkWalls != null)
            chunkWalls.Configure(configuration);
    }

    public void DisplayLockedElement()
    {
        unlockedElement.SetActive(false);
        lockedElement.SetActive(true);
    }

    private void DisplayUnlockElement()
    {
        lockedElement.SetActive(false);
        unlockedElement.SetActive(true);
    }

    public void TryToUnlock()
    {
        CashManager cashManager = CashManager.Instance;

        if (cashManager == null || cashManager.GetCoin() <= 0)
            return;

        currentPrice--;
        cashManager.ReduceCoin(1);
        SetChunkPriceUI(currentPrice);
        SaveChunk(false);

        if (currentPrice <= 0)
            UnlockChunk();
    }

    private void UnlockChunk(bool triggerAction = true)
    {
        DisplayUnlockElement();
        chunkUnlocked = true;
        SaveChunk(true);

        if (triggerAction)
            onChunkUnlock?.Invoke();
    }

    private void SaveChunk(bool saveImmediately)
    {
        ChunkSaveManager manager = ChunkSaveManager.Instance != null
            ? ChunkSaveManager.Instance
            : FindFirstObjectByType<ChunkSaveManager>();

        if (manager != null)
            manager.SaveDirtyChunk(this, saveImmediately);
    }

    public void SetChunkPriceUI(int price)
    {
        if (chunksPriceText != null)
            chunksPriceText.text = price.ToString();
    }

    public int GetChunkID()
    {
        return chunkID;
    }

    public int GetInitialPrice()
    {
        return initialPrice;
    }

    public int GetChunkCurrentPrice()
    {
        return currentPrice;
    }

    public void SetChunkCurrentPrice(int price)
    {
        currentPrice = price;
    }

    public bool IsChunkUnlocked()
    {
        return chunkUnlocked;
    }

    public void SetIsChunkUnlock(bool isChunkUnlocked)
    {
        chunkUnlocked = isChunkUnlocked;
    }
}
