using System.Collections.Generic;
using UnityEngine;

public class CropSaveManager : MonoBehaviour
{
    public static CropSaveManager Instance;

    private readonly Dictionary<string, CropFieldSaveData> fieldLookup = new Dictionary<string, CropFieldSaveData>();
    private SaveManager saveManager;
    private GameSaveData cachedGameData;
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
        if (initialized && saveManager != null && cachedGameData == saveManager.gameData)
            return true;

        saveManager = SaveManager.Instance != null
            ? SaveManager.Instance
            : FindFirstObjectByType<SaveManager>();

        if (saveManager == null)
        {
            Debug.LogError("CropSaveManager: No SaveManager found in the scene.", this);
            return false;
        }

        if (saveManager.gameData == null)
            saveManager.LoadGame();

        if (saveManager.gameData.cropFields == null)
            saveManager.gameData.cropFields = new List<CropFieldSaveData>();

        fieldLookup.Clear();

        foreach (CropFieldSaveData data in saveManager.gameData.cropFields)
        {
            if (data != null && !string.IsNullOrEmpty(data.fieldID))
                fieldLookup[data.fieldID] = data;
        }

        cachedGameData = saveManager.gameData;
        initialized = true;
        return true;
    }

    public void RegisterOrRestoreField(CropField field)
    {
        if (field == null || !EnsureInitialized())
            return;

        string fieldID = field.GetFieldID();

        if (fieldLookup.TryGetValue(fieldID, out CropFieldSaveData data))
        {
            field.RestoreFromSave(data);
            return;
        }

        data = field.CreateSaveData(fieldID);
        fieldLookup.Add(fieldID, data);
        saveManager.gameData.cropFields.Add(data);
    }

    public void SaveField(CropField field)
    {
        if (field == null || !EnsureInitialized())
            return;

        string fieldID = field.GetFieldID();
        CropFieldSaveData fresh = field.CreateSaveData(fieldID);

        if (fieldLookup.TryGetValue(fieldID, out CropFieldSaveData data))
        {
            data.fieldState = fresh.fieldState;
            data.tilesSown = fresh.tilesSown;
            data.tilesWatered = fresh.tilesWatered;
            data.tilesHarvest = fresh.tilesHarvest;
            data.tileStates.Clear();
            data.tileStates.AddRange(fresh.tileStates);
        }
        else
        {
            fieldLookup.Add(fieldID, fresh);
            saveManager.gameData.cropFields.Add(fresh);
        }

        saveManager.SaveGame();
    }
}
