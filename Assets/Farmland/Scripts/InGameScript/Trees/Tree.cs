using System;
using PrimeTween;
using UnityEngine;

public class Tree : MonoBehaviour
{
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

    public static Action<CropData> onFruitHarvest;

    private void Start()
    {
        treeManager = FindFirstObjectByType<TreeManager>();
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
        for (int i = 0; i < fruitParent.childCount; i++)
        {
            Fruit currentFruit = fruitParent.GetChild(i).GetComponent<Fruit>();

            float fruitPercent = ((float)i / fruitParent.childCount);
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
        onFruitHarvest.Invoke(currentFruit.CropData);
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

    private void UpdateMaterial()
    {
        foreach (Renderer treeRenderer in renderers)
        {
            if (treeRenderer != null)
                treeRenderer.material.SetFloat("_Magnitude", shakeMagnitude);
        }

        foreach (Transform fruitT in fruitParent)
        {
            Fruit apple = fruitT.GetComponent<Fruit>();

            if (apple.IsFree())
                continue;

            apple.Shake(shakeMagnitude);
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
        if (fruitParent.childCount == 0)
            return false;

        for (int i = 0; i < fruitParent.childCount; i++)
        {
            if (!fruitParent.GetChild(i).GetComponent<Fruit>().isFruitReady())
                return false;
        }

        return true;
    }

    private void ResetTree()
    {
        for (int i = 0; i < fruitParent.childCount; i++)
            fruitParent.GetChild(i).GetComponent<Fruit>().Reset();

        shakeSliderValue = 0;
    }

    private void OnDisable()
    {
        if (shakeTween.isAlive)
            shakeTween.Stop();

        shakeTween = default;
    }
}
