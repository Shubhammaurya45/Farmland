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
        if (currentPrice <= 0)
            UnlockChunk(false);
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
        if (CashManager.Instance.GetCoin() <= 0)
            return;

        currentPrice--;
        CashManager.Instance.ReduceCoin(1);
        SetChunkPriceUI(currentPrice);
        FindFirstObjectByType<ChunkSaveManager>().SaveDirtyChunk(this);

        if (currentPrice <= 0)
            UnlockChunk();
    }

    private void UnlockChunk(bool triggerAction = true)
    {
        DisplayUnlockElement();
        chunkUnlocked = true;
        FindFirstObjectByType<ChunkSaveManager>().SaveDirtyChunk(this);

        if (triggerAction)
            onChunkUnlock?.Invoke();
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
