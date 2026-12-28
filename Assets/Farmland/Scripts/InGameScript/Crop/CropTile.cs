using System;
using PrimeTween;
using UnityEngine;

public class CropTile : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField]
    private Transform cropParent;
    private MeshRenderer meshRenderer;
    private Material tileMaterial;
    private Tween colorTween;

    private Crop crop;

    public CropTileState currentCropState;

    [Header("Events")]
    public static Action<CropData> onCropHarvest;

    private void Awake()
    {
        meshRenderer = GetComponentInChildren<MeshRenderer>(true);

        if (meshRenderer != null)
            tileMaterial = meshRenderer.material;

        currentCropState = CropTileState.Empty;
    }

    public void RestoreState(CropTileState state, CropData cropData)
    {
        StopColorTween();

        if (crop != null)
        {
            Destroy(crop.gameObject);
            crop = null;
        }

        currentCropState = state;

        if (state == CropTileState.Empty)
        {
            SetTileColorImmediate(Color.white);
            return;
        }

        if (cropData == null || cropData.cropPrefab == null)
        {
            SetTileColorImmediate(Color.white);
            return;
        }

        crop = Instantiate(
            cropData.cropPrefab,
            transform.position,
            Quaternion.identity,
            cropParent
        );

        bool isWatered = state == CropTileState.Watered || state == CropTileState.Harvest;

        if (isWatered)
            crop.GrowImmediately();

        SetTileColorImmediate(isWatered ? Color.white * 0.3f : Color.white);
    }

    private void SetTileColorImmediate(Color color)
    {
        Material material = GetTileMaterial();

        if (material != null)
            material.color = color;
    }

    public void Sow(CropData cropData)
    {
        currentCropState = CropTileState.Sown;
        crop = Instantiate(
            cropData.cropPrefab,
            transform.position,
            Quaternion.identity,
            cropParent
        );
    }

    public void Water(CropData cropData)
    {
        currentCropState = CropTileState.Watered;
        StartColorTransition(Color.white * 0.3f, 1f);
        crop.ScaleUp();
    }

    public void Harvest(CropData cropData)
    {
        currentCropState = CropTileState.Empty;
        crop.ScaleDown();
        StartColorTransition(Color.white, 1f);
        onCropHarvest?.Invoke(cropData);
    }

    private void StartColorTransition(Color targetColor, float duration)
    {
        StopColorTween();

        Material material = GetTileMaterial();

        if (material == null)
            return;

        colorTween = Tween.MaterialColor(material, targetColor, duration, Ease.Linear);
    }

    private void StopColorTween()
    {
        if (colorTween.isAlive)
            colorTween.Stop();

        colorTween = default;
    }

    private Material GetTileMaterial()
    {
        if (meshRenderer == null)
            meshRenderer = GetComponentInChildren<MeshRenderer>(true);

        if (tileMaterial == null && meshRenderer != null)
            tileMaterial = meshRenderer.material;

        return tileMaterial;
    }

    public bool IsEmpty()
    {
        return currentCropState == CropTileState.Empty;
    }

    public bool IsSown()
    {
        return currentCropState == CropTileState.Sown;
    }

    public bool IsWater()
    {
        return currentCropState == CropTileState.Watered;
    }

    public bool IsHarvest()
    {
        return currentCropState == CropTileState.Harvest;
    }
}
