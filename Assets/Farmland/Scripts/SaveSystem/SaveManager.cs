using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public GameSaveData gameData;

    private const string SAVE_FILE = "MyGameSave";
    private const float SAVE_DELAY = 1.5f;

    private bool savePending;
    private float saveAt;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (transform.parent != null)
            transform.SetParent(null);

        DontDestroyOnLoad(gameObject);

        LoadGame();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void RequestSave()
    {
        if (savePending)
            return;

        savePending = true;
        saveAt = Time.unscaledTime + SAVE_DELAY;
    }

    private void Update()
    {
        if (savePending && Time.unscaledTime >= saveAt)
            SaveGame();
    }

    public void SaveGame()
    {
        savePending = false;
        SaveSystem.Save(gameData, SAVE_FILE);
    }

    public void LoadGame()
    {
        bool hadSave = SaveSystem.HasSave(SAVE_FILE);
        gameData = SaveSystem.Load<GameSaveData>(SAVE_FILE);

        if (gameData == null)
            gameData = new GameSaveData();

        if (!hadSave)
        {
            gameData.coins = GameSaveData.STARTING_COINS;
            SaveGame();
        }

        if (gameData.chunks == null)
            gameData.chunks = new List<ChunkSaveData>();

        if (gameData.inventory == null)
            gameData.inventory = new List<InventoryItemSaveData>();

        if (gameData.cropFields == null)
            gameData.cropFields = new List<CropFieldSaveData>();
    }

    public void DeleteGame()
    {
        savePending = false;
        SaveSystem.DeleteSave(SAVE_FILE);

        gameData = new GameSaveData();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SaveGame();
        }
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }
}