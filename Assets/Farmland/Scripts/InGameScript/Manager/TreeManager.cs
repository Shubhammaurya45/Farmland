using System;
using UnityEngine;

public class TreeManager : MonoBehaviour
{
    public static Action<Tree> enteredInTreeZone;
    public static Action exitTreeMode;
    public static TreeManager Instance;

    private Tree tree;
    private bool isInTreeZone;
    private bool isInTreeMode;
    private bool isTreeButtonShown;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void OnEnable()
    {
        PlayerDetection.playerEnterTreeZone += PlayerEnterTreeZoneCallBack;
        PlayerDetection.playerExitTreeZone += PlayerExitTreeZoneCallBack;
    }

    private void OnDisable()
    {
        PlayerDetection.playerEnterTreeZone -= PlayerEnterTreeZoneCallBack;
        PlayerDetection.playerExitTreeZone -= PlayerExitTreeZoneCallBack;
    }

    private void Start()
    {
        UIManager.Instance?.TreeUIButton.onClick.AddListener(TreeClickCallBack);
    }

    private void OnDestroy()
    {
        UIManager.Instance?.TreeUIButton.onClick.RemoveListener(TreeClickCallBack);

        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (!isInTreeZone || isInTreeMode || tree == null)
            return;

        SetTreeButtonVisible(tree.IsFruitReady());
    }

    private void PlayerEnterTreeZoneCallBack(Tree enteredTree)
    {
        tree = enteredTree;
        isInTreeZone = true;
        UpdateTreeButtonUI();
        SetTreeButtonVisible(tree.IsFruitReady());
    }

    private void PlayerExitTreeZoneCallBack(Tree exitedTree)
    {
        if (tree != exitedTree)
            return;

        tree = null;
        isInTreeZone = false;
        SetTreeButtonVisible(false);
    }

    public void TreeClickCallBack()
    {
        if (tree == null || !tree.IsFruitReady())
        {
            SetTreeButtonVisible(false);
            return;
        }

        isInTreeMode = true;
        SetTreeButtonVisible(false);
        tree.EnableTreeCamera();
        UIManager.Instance?.ShowShakeUIContainer();
        UIManager.Instance?.UpdateShakeSliderValue(0);
        enteredInTreeZone?.Invoke(tree);
    }

    private void UpdateTreeButtonUI()
    {
        if (tree == null)
            return;

        Fruit fruit = tree.GetComponentInChildren<Fruit>();
        if (fruit != null)
            UIManager.Instance?.UpdateFruitIcon(fruit.CropData.cropIcon);
    }

    private void SetTreeButtonVisible(bool visible)
    {
        if (isTreeButtonShown == visible)
            return;

        isTreeButtonShown = visible;

        if (visible)
            UIManager.Instance?.ShowTreeUIContainer();
        else
            UIManager.Instance?.HideTreeUIContainer();
    }

    public void ExitTreeMode()
    {
        isInTreeMode = false;
        exitTreeMode?.Invoke();
        SetTreeButtonVisible(false);
    }
}
