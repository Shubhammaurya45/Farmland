using System;
using System.Collections.Generic;
using UnityEngine;

public class CropField : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField]
    private Transform tileParent;

    [SerializeField]
    private CropData cropData;

    [Header("Setting")]
    private List<CropTile> cropTiles = new List<CropTile>();
    private int tilesSown;
    private int tilesWatered;
    private int tilesHarvest;
    public CropFieldState fieldState;
    private CropSaveManager cropSaveManager;
    private string cachedFieldID;

    [Header("Action")]
    public static Action<CropField> onFullySown;
    public static Action<CropField> onFullyWatered;
    public static Action<CropField> onFullyHarvest;

    private void Awake()
    {
        fieldState = CropFieldState.Empty;
        tilesSown = 0;
        tilesWatered = 0;
        tilesHarvest = 0;
        StoreTiles();
    }

    private void Start()
    {
        CropSaveManager manager = GetCropSaveManager();

        if (manager != null)
            manager.RegisterOrRestoreField(this);
    }

    private void StoreTiles()
    {
        if (tileParent == null)
            return;

        cropTiles.Clear();

        for (int i = 0; i < tileParent.childCount; i++)
        {
            CropTile cropTile = tileParent.GetChild(i).GetComponent<CropTile>();

            if (cropTile != null)
                cropTiles.Add(cropTile);
        }
    }

    public void SeedsCollidedCallBack(Vector3[] seedPositions)
    {
        for (int i = 0; i < seedPositions.Length; i++)
        {
            CropTile closetCropTile = GetClosetCropTile(seedPositions[i]);

            if (closetCropTile == null)
                continue;
            if (!closetCropTile.IsEmpty())
                continue;

            Sow(closetCropTile);
        }
    }

    private void Sow(CropTile cropTile)
    {
        cropTile.Sow(cropData);
        tilesSown++;

        if (tilesSown == cropTiles.Count)
            FieldFullSown();

        SaveField();
    }

    private void FieldFullSown()
    {
        fieldState = CropFieldState.FullSown;
        onFullySown?.Invoke(this);
    }

    public void WaterCollidedCallBack(Vector3[] waterPositions)
    {
        for (int i = 0; i < waterPositions.Length; i++)
        {
            CropTile closetCropTile = GetClosetCropTile(waterPositions[i]);

            if (closetCropTile == null)
                continue;
            if (!closetCropTile.IsSown())
                continue;

            Water(closetCropTile);
        }
    }

    private void Water(CropTile cropTile)
    {
        cropTile.Water(cropData);
        tilesWatered++;

        if (tilesWatered == cropTiles.Count)
            FieldFullWatered();

        SaveField();
    }

    private void FieldFullWatered()
    {
        fieldState = CropFieldState.FullWatered;
        onFullyWatered?.Invoke(this);
    }

    public void Harvest(Transform harvestRange)
    {
        float harvestRadius = harvestRange.localScale.x;

        for (int i = 0; i < cropTiles.Count; i++)
        {
            if (cropTiles[i].IsEmpty())
                continue;

            float distanceCropTileSphere = Vector3.Distance(
                harvestRange.position,
                cropTiles[i].transform.position
            );
            if (distanceCropTileSphere <= harvestRadius)
                HarvestTile(cropTiles[i]);
        }
    }

    private void HarvestTile(CropTile cropTile)
    {
        cropTile.Harvest(cropData);
        tilesHarvest++;

        if (tilesHarvest == cropTiles.Count)
            FieldFullHarvest();

        SaveField();
    }

    private void FieldFullHarvest()
    {
        tilesSown = 0;
        tilesWatered = 0;
        tilesHarvest = 0;
        fieldState = CropFieldState.Empty;
        onFullyHarvest?.Invoke(this);
    }

    private CropTile GetClosetCropTile(Vector3 seedPosition)
    {
        float minDistance = 5000;
        int closetCropTileIndex = -1;
        for (int i = 0; i < cropTiles.Count; i++)
        {
            CropTile cropTile = cropTiles[i];
            float distanceTileSeed = Vector3.Distance(cropTile.transform.position, seedPosition);
            if (distanceTileSeed < minDistance)
            {
                minDistance = distanceTileSeed;
                closetCropTileIndex = i;
            }
        }
        if (closetCropTileIndex == -1)
        {
            return null;
        }
        return cropTiles[closetCropTileIndex];
    }

    public string GetFieldID()
    {
        if (cachedFieldID == null)
        {
            Chunks chunk = GetComponentInParent<Chunks>(true);
            string path = BuildRelativePath(chunk != null ? chunk.transform : null);

            cachedFieldID = chunk != null
                ? "Chunk" + chunk.GetChunkID() + ":" + path
                : "Global:" + path;
        }

        return cachedFieldID;
    }

    private string BuildRelativePath(Transform root)
    {
        List<string> parts = new List<string>();
        Transform current = transform;

        while (current != null && current != root)
        {
            parts.Add(current.name);
            current = current.parent;
        }

        parts.Reverse();
        return string.Join("/", parts);
    }

    public CropFieldSaveData CreateSaveData(string fieldID)
    {
        CropFieldSaveData data = new CropFieldSaveData();
        data.fieldID = fieldID;
        WriteSaveData(data);
        return data;
    }

    public void WriteSaveData(CropFieldSaveData data)
    {
        if (data == null)
            return;

        data.fieldState = fieldState;
        data.tilesSown = tilesSown;
        data.tilesWatered = tilesWatered;
        data.tilesHarvest = tilesHarvest;

        if (data.tileStates == null)
            data.tileStates = new List<int>();

        data.tileStates.Clear();

        for (int i = 0; i < cropTiles.Count; i++)
            data.tileStates.Add((int)cropTiles[i].currentCropState);
    }

    public void RestoreFromSave(CropFieldSaveData data)
    {
        if (data == null)
            return;

        int savedTileCount = data.tileStates != null ? data.tileStates.Count : 0;

        for (int i = 0; i < cropTiles.Count; i++)
        {
            CropTileState tileState = CropTileState.Empty;

            if (i < savedTileCount && Enum.IsDefined(typeof(CropTileState), data.tileStates[i]))
                tileState = (CropTileState)data.tileStates[i];

            cropTiles[i].RestoreState(tileState, cropData);
        }

        if (savedTileCount == cropTiles.Count && Enum.IsDefined(typeof(CropFieldState), data.fieldState))
        {
            fieldState = data.fieldState;
            tilesSown = data.tilesSown;
            tilesWatered = data.tilesWatered;
            tilesHarvest = data.tilesHarvest;
        }
        else
        {
            RecalculateStateFromTiles();
        }
    }

    private void RecalculateStateFromTiles()
    {
        tilesSown = 0;
        tilesWatered = 0;
        tilesHarvest = 0;

        for (int i = 0; i < cropTiles.Count; i++)
        {
            if (cropTiles[i].IsEmpty())
                continue;

            tilesSown++;

            if (cropTiles[i].IsWater())
                tilesWatered++;
        }

        if (cropTiles.Count > 0 && tilesWatered == cropTiles.Count)
            fieldState = CropFieldState.FullWatered;
        else if (cropTiles.Count > 0 && tilesSown == cropTiles.Count)
            fieldState = CropFieldState.FullSown;
        else
            fieldState = CropFieldState.Empty;
    }

    private CropSaveManager GetCropSaveManager()
    {
        if (cropSaveManager == null)
        {
            cropSaveManager = CropSaveManager.Instance != null
                ? CropSaveManager.Instance
                : FindFirstObjectByType<CropSaveManager>();
        }

        return cropSaveManager;
    }

    private void SaveField()
    {
        CropSaveManager manager = GetCropSaveManager();

        if (manager != null)
            manager.SaveField(this);
    }
}
