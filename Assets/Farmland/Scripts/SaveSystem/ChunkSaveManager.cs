using System.Collections.Generic;
using UnityEngine;

public class ChunkSaveManager : MonoBehaviour
{
    public static ChunkSaveManager Instance;

    private readonly Dictionary<int, ChunkSaveData> chunkLookup = new Dictionary<int, ChunkSaveData>();
    private SaveManager saveManager;
    private bool initialized;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private bool EnsureInitialized()
    {
        if (initialized)
            return true;

        saveManager = SaveManager.Instance != null
            ? SaveManager.Instance
            : FindFirstObjectByType<SaveManager>();

        if (saveManager == null)
        {
            Debug.LogError("ChunkSaveManager: No SaveManager found in the scene.", this);
            return false;
        }

        if (saveManager.gameData == null)
            saveManager.LoadGame();

        if (saveManager.gameData.chunks == null)
            saveManager.gameData.chunks = new List<ChunkSaveData>();

        chunkLookup.Clear();

        foreach (ChunkSaveData data in saveManager.gameData.chunks)
        {
            if (data != null)
                chunkLookup[data.chunkID] = data;
        }

        initialized = true;
        return true;
    }

    public void RegisterChunk(Chunks chunk)
    {
        if (chunk == null || !EnsureInitialized())
            return;

        bool startsUnlocked = chunk.IsChunkUnlocked();

        if (chunkLookup.TryGetValue(chunk.GetChunkID(), out ChunkSaveData data))
        {
            chunk.SetChunkCurrentPrice(data.currentPrice);
            chunk.SetIsChunkUnlock(data.isUnlocked);
        }
        else
        {
            data = new ChunkSaveData(
                chunk.GetChunkID(),
                startsUnlocked ? 0 : chunk.GetInitialPrice(),
                startsUnlocked
            );
            chunkLookup.Add(data.chunkID, data);
            saveManager.gameData.chunks.Add(data);
        }

        if (startsUnlocked)
        {
            data.currentPrice = 0;
            data.isUnlocked = true;
            chunk.SetChunkCurrentPrice(0);
            chunk.SetIsChunkUnlock(true);
        }

        chunk.Initialize(data.currentPrice);
    }

    public void UpdateChunk(Chunks chunk)
    {
        if (chunk == null || !chunkLookup.TryGetValue(chunk.GetChunkID(), out ChunkSaveData data))
            return;

        data.currentPrice = chunk.GetChunkCurrentPrice();
        data.isUnlocked = chunk.IsChunkUnlocked();
    }

    public void SaveDirtyChunk(Chunks chunk, bool saveImmediately = false)
    {
        if (!EnsureInitialized())
            return;

        UpdateChunk(chunk);

        if (saveImmediately)
            saveManager.SaveGame();
        else
            saveManager.RequestSave();
    }
}