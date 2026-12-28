using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField]
    private GameObject cropToolUI;

    [SerializeField]
    private GameObject SowToolButton;

    [SerializeField]
    private GameObject waterToolButton;

    [SerializeField]
    private GameObject harvestToolButton;

    [SerializeField]
    private GameObject treeUIContainer;

    [SerializeField]
    private Button treeUIButton;
    public Button TreeUIButton => treeUIButton;

    [SerializeField]
    private Image fruitIcon;

    [SerializeField]
    private GameObject shakeUIContainer;

    [SerializeField]
    private TreeShakeButtonInput shakeButton;

    [SerializeField]
    private GameObject shakeButtonContainer;

    [SerializeField]
    private Slider shakeProgressSlider;

    public TreeShakeButtonInput ShakeButtonUI => shakeButton;

    private int lastCropToolState = -1;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        HideTreeUIContainer();
        HideShakeUIContainer();
        HideCropToolUI();
        UpdateShakeSliderValue(0);
    }

    public void ShowCropToolUI(CropFieldState state)
    {
        cropToolUI.SetActive(true);
        UpdateCropToolUI(state);
    }

    public void HideCropToolUI()
    {
        cropToolUI.SetActive(false);
        lastCropToolState = -1;
    }

    public void UpdateCropToolUI(CropFieldState state)
    {
        int stateValue = (int)state;

        if (lastCropToolState == stateValue)
            return;

        lastCropToolState = stateValue;
        SowToolButton.SetActive(state == CropFieldState.Empty);
        waterToolButton.SetActive(state == CropFieldState.FullSown);
        harvestToolButton.SetActive(state == CropFieldState.FullWatered);
    }

    public void ShowTreeUIContainer() => treeUIContainer?.SetActive(true);

    public void HideTreeUIContainer() => treeUIContainer?.SetActive(false);

    public void ShowShakeUIContainer() => shakeUIContainer?.SetActive(true);

    public void HideShakeUIContainer() => shakeUIContainer?.SetActive(false);

    public void ShowShakeButtonContainer() => shakeButtonContainer.SetActive(true);

    public void HideShakeButtonContainer() => shakeButtonContainer.SetActive(false);

    public void UpdateShakeSliderValue(float value) => shakeProgressSlider.value = value;

    public void UpdateFruitIcon(Sprite icon) => fruitIcon.sprite = icon;
}
