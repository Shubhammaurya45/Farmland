using System;
using PrimeTween;
using UnityEngine;

public class Tree : MonoBehaviour
{
    private static readonly int MagnitudeId = Shader.PropertyToID("_Magnitude");

    private TreeManager treeManager;

    [SerializeField]
    private Renderer[] renderers;

    [SerializeField]
    private Transform fruitParent;

    [SerializeField]
    private GameObject treeCam;

    [Header("Setting")]
    [SerializeField]
    private float maxShakeMagnitude = 0.01f;

    [SerializeField]
    private float shakeDuration = 0.15f;

    [SerializeField]
    private float shakeIncrement;
    private float shakeSliderValue;

    private float shakeMagnitude;
    private Tween shakeTween;
    private Fruit[] fruits;
    private Material[] treeMaterials;

    public static Action<CropData> onFruitHarvest;

    private void Start()
    {
        treeManager = TreeManager.Instance != null
            ? TreeManager.Instance
            : FindFirstObjectByType<TreeManager>();
        CacheFruits();
        CacheMaterials();
        DisableTreeCamera();
        UpdateMaterial();
    }

    public void EnableTreeCamera() => treeCam.SetActive(true);

    public void DisableTreeCamera() => treeCam.SetActive(false);

    public void Shake()
    {
        StartShake(maxShakeMagnitude);
        shakeSliderValue += shakeIncrement;
        UIManager.Instance.UpdateShakeSliderValue(shakeSliderValue);

        if (fruits == null)
            CacheFruits();

        int fruitCount = fruits.Length;

        for (int i = 0; i < fruitCount; i++)
        {
            Fruit currentFruit = fruits[i];

            if (currentFruit == null)
                continue;

            float fruitPercent = ((float)i / fruitCount);
            if (shakeSliderValue > fruitPercent && !currentFruit.IsFree())
                ReleaseFruit(currentFruit);
        }

        if (shakeSliderValue >= 1)
        {
            ExitTreeMode();
        }
    }

    private void ReleaseFruit(Fruit currentFruit)
    {
        currentFruit.Release();
        onFruitHarvest?.Invoke(currentFruit.CropData);
    }

    public void StopShake()
    {
        StartShake(0f);
    }

    private void StartShake(float targetMagnitude)
    {
        if (shakeTween.isAlive)
            shakeTween.Stop();

        shakeTween = Tween.Custom(
            this,
            shakeMagnitude,
            targetMagnitude,
            shakeDuration,
            OnShakeValueChanged,
            Ease.Linear
        );
    }

    private void OnShakeValueChanged(Tree target, float value)
    {
        target.shakeMagnitude = value;
        target.UpdateMaterial();
    }

    private void CacheFruits()
    {
        if (fruitParent == null)
        {
            fruits = Array.Empty<Fruit>();
            return;
        }

        int count = fruitParent.childCount;
        fruits = new Fruit[count];

        for (int i = 0; i < count; i++)
            fruits[i] = fruitParent.GetChild(i).GetComponent<Fruit>();
    }

    private void CacheMaterials()
    {
        if (renderers == null)
        {
            treeMaterials = Array.Empty<Material>();
            return;
        }

        treeMaterials = new Material[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
            treeMaterials[i] = renderers[i] != null ? renderers[i].material : null;
    }

    private void UpdateMaterial()
    {
        if (treeMaterials == null)
            CacheMaterials();

        for (int i = 0; i < treeMaterials.Length; i++)
        {
            Material treeMaterial = treeMaterials[i];

            if (treeMaterial != null)
                treeMaterial.SetFloat(MagnitudeId, shakeMagnitude);
        }

        if (fruits == null)
            CacheFruits();

        for (int i = 0; i < fruits.Length; i++)
        {
            Fruit fruit = fruits[i];

            if (fruit == null || fruit.IsFree())
                continue;

            fruit.Shake(shakeMagnitude);
        }
    }

    private void ExitTreeMode()
    {
        shakeSliderValue = 0;
        UIManager.Instance.UpdateShakeSliderValue(0);
        StopShake();
        AudioManager.Instance.StopTreeShakeSound();
        UIManager.Instance.HideShakeButtonContainer();
        DisableTreeCamera();
        treeManager.ExitTreeMode();
        ResetTree();
    }

    public bool IsFruitReady()
    {
        if (fruits == null)
            CacheFruits();

        if (fruits.Length == 0)
            return false;

        for (int i = 0; i < fruits.Length; i++)
        {
            if (fruits[i] == null || !fruits[i].isFruitReady())
                return false;
        }

        return true;
    }

    private void ResetTree()
    {
        if (fruits == null)
            CacheFruits();

        for (int i = 0; i < fruits.Length; i++)
        {
            if (fruits[i] != null)
                fruits[i].Reset();
        }

        shakeSliderValue = 0;
    }

    private void OnDisable()
    {
        if (shakeTween.isAlive)
            shakeTween.Stop();

        shakeTween = default;
    }
}
