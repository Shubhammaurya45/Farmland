using UnityEngine;

public class PlayerAudioEvents : MonoBehaviour
{
    public void CropHarvest()
    {
        AudioManager.Instance?.PlayCropHarvestSound();
    }

    public void CoinCollect()
    {
        AudioManager.Instance?.PlayCoinCollectSound();
    }

    public void PlantSeed()
    {
        AudioManager.Instance?.PlayPlantSeedSound();
    }

    public void CropWater()
    {
        AudioManager.Instance?.PlayCropWaterSound();
    }
}
